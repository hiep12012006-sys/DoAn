using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace DoAn.Services
{
    public class GeminiChatTurn
    {
        public string Role { get; set; } = "user";
        public string Text { get; set; } = string.Empty;
    }

    public class GeminiAiResult
    {
        public string Reply { get; set; } = string.Empty;
        public List<int> ProductIds { get; set; } = new();
        public List<string> QuickReplies { get; set; } = new();
        public string ModelUsed { get; set; } = string.Empty;
    }

    public class GeminiChatService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;
        private readonly ILogger<GeminiChatService> _logger;

        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public GeminiChatService(
            IHttpClientFactory httpClientFactory,
            IConfiguration config,
            ILogger<GeminiChatService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _config = config;
            _logger = logger;
        }

        public string? GetApiKey()
        {
            var key = _config["Gemini:ApiKey"];
            if (string.IsNullOrWhiteSpace(key) || key.StartsWith("PASTE_", StringComparison.OrdinalIgnoreCase) || key.StartsWith("YOUR_", StringComparison.OrdinalIgnoreCase))
            {
                key = Environment.GetEnvironmentVariable("GEMINI_API_KEY")
                      ?? Environment.GetEnvironmentVariable("GOOGLE_API_KEY");
            }

            return string.IsNullOrWhiteSpace(key) ? null : key.Trim();
        }

        public bool IsConfigured => !string.IsNullOrWhiteSpace(GetApiKey());

        public async Task<GeminiAiResult?> AskAsync(
            string userMessage,
            List<GeminiChatTurn>? history,
            string storeContextPrompt,
            CancellationToken ct = default)
        {
            var apiKey = GetApiKey();
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return null;
            }

            var configuredModel = _config["Gemini:Model"];
            var candidateModels = new List<string>();
            if (!string.IsNullOrWhiteSpace(configuredModel))
            {
                candidateModels.Add(configuredModel.Trim());
            }
            foreach (var fallback in new[] { "gemini-3.5-flash", "gemini-3.5-flash-lite", "gemini-3.6-flash", "gemini-3-flash-preview", "gemini-2.5-flash", "gemini-2.0-flash" })
            {
                if (!candidateModels.Contains(fallback, StringComparer.OrdinalIgnoreCase))
                {
                    candidateModels.Add(fallback);
                }
            }

            var systemInstruction = BuildSystemInstruction(storeContextPrompt);
            var contents = BuildContents(userMessage, history);

            var payload = new
            {
                systemInstruction = new
                {
                    parts = new[] { new { text = systemInstruction } }
                },
                contents,
                generationConfig = new
                {
                    temperature = 0.45,
                    topP = 0.9,
                    maxOutputTokens = 900,
                    responseMimeType = "application/json",
                    responseSchema = new
                    {
                        type = "OBJECT",
                        properties = new
                        {
                            reply = new
                            {
                                type = "STRING",
                                description = "Câu trả lời thân thiện bằng tiếng Việt của trợ lý AI TapHoa247."
                            },
                            productIds = new
                            {
                                type = "ARRAY",
                                description = "Danh sách tối đa 6 ID sản phẩm có thật trong danh mục cửa hàng liên quan trực tiếp tới câu trả lời.",
                                items = new { type = "INTEGER" }
                            },
                            quickReplies = new
                            {
                                type = "ARRAY",
                                description = "Danh sách 3 đến 4 gợi ý câu hỏi ngắn gọn tiếp theo cho khách hàng (dưới 28 ký tự mỗi gợi ý).",
                                items = new { type = "STRING" }
                            }
                        },
                        required = new[] { "reply", "productIds", "quickReplies" }
                    }
                }
            };

            var jsonBody = JsonSerializer.Serialize(payload, JsonOpts);
            var client = _httpClientFactory.CreateClient("GeminiClient");
            bool isVertexExpressKey = apiKey.StartsWith("AQ.", StringComparison.OrdinalIgnoreCase);

            foreach (var model in candidateModels)
            {
                var endpoints = isVertexExpressKey
                    ? new[]
                    {
                        $"https://aiplatform.googleapis.com/v1/publishers/google/models/{model}:generateContent?key={Uri.EscapeDataString(apiKey)}",
                        $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent"
                    }
                    : new[]
                    {
                        $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent",
                        $"https://aiplatform.googleapis.com/v1/publishers/google/models/{model}:generateContent?key={Uri.EscapeDataString(apiKey)}"
                    };

                foreach (var url in endpoints)
                {
                    try
                    {
                        using var req = new HttpRequestMessage(HttpMethod.Post, url);
                        req.Headers.Add("x-goog-api-key", apiKey);
                        req.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                        using var resp = await client.SendAsync(req, ct);
                        var respBody = await resp.Content.ReadAsStringAsync(ct);

                        if (!resp.IsSuccessStatusCode)
                        {
                            _logger.LogWarning("Gemini model {Model} at {Url} returned HTTP {Status}: {Body}", model, url.Split('?')[0], (int)resp.StatusCode, respBody);
                            // Nếu sai endpoint cho loại key (400/401/403) thì thử endpoint còn lại; nếu sai tên model (404) hoặc quá tải (429/503) thì chuyển tiếp
                            continue;
                        }

                        var parsed = ParseGeminiResponse(respBody, model);
                        if (parsed != null && !string.IsNullOrWhiteSpace(parsed.Reply))
                        {
                            return parsed;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error calling Google Gemini model {Model}", model);
                    }
                }
            }

            return null;
        }

        private static string BuildSystemInstruction(string storeContextPrompt)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Bạn là Trợ lý AI thông minh của cửa hàng tạp hóa & siêu thị mini TapHoa247.");
            sb.AppendLine("Phong cách giao tiếp: thân thiện, nhiệt tình, tự nhiên, ngắn gọn, rõ ràng bằng tiếng Việt.");
            sb.AppendLine("Quy tắc bắt buộc:");
            sb.AppendLine("1. CHỈ giới thiệu, báo giá và gợi ý các sản phẩm CÓ TRONG DỮ LIỆU CỬA HÀNG bên dưới. Tuyệt đối không tự bịa tên sản phẩm, giá bán, tồn kho hoặc mã voucher không có thật.");
            sb.AppendLine("2. Khi nhắc tới hoặc gợi ý sản phẩm cụ thể, hãy đưa đúng ID của sản phẩm đó vào mảng `productIds` (tối đa 6 sản phẩm phù hợp nhất) để giao diện hiển thị thẻ sản phẩm kèm nút Thêm vào giỏ.");
            sb.AppendLine("3. Nếu khách hỏi tư vấn nấu ăn, lên thực đơn (bữa sáng, bữa cơm gia đình, ăn vặt...), mua theo ngân sách (ví dụ 50k, 100k, 200k), so sánh giá, hoặc hỏi mẹo gia đình: hãy tính toán hợp lý dựa trên giá thực tế (ưu tiên giá đang Sale) và gợi ý combo tiết kiệm.");
            sb.AppendLine("4. Thông tin cố định của TapHoa247: Địa chỉ Số 182 Lê Duẩn, TP. Vinh, Nghệ An · Hotline/Zalo: 0387.843.935 · Mở cửa 06:00 – 22:30 (đặt online 24/7) · Miễn phí giao hàng cho đơn từ 200.000₫ trong bán kính 3km · Hỗ trợ thanh toán COD, VietQR MB Bank và VNPay.");
            sb.AppendLine("5. Không dùng cú pháp Markdown phức tạp như bảng hoặc tiêu đề `#`; hãy dùng gạch đầu dòng `•` và xuống dòng gọn đẹp vì khung chat hiển thị dạng văn bản thuần.");
            sb.AppendLine();
            sb.AppendLine("=== DỮ LIỆU THỜI GIAN THỰC TẠI TAPHOA247 ===");
            sb.AppendLine(storeContextPrompt);
            return sb.ToString();
        }

        private static List<object> BuildContents(string userMessage, List<GeminiChatTurn>? history)
        {
            var list = new List<object>();

            if (history != null && history.Count > 0)
            {
                foreach (var turn in history.TakeLast(8))
                {
                    var text = (turn?.Text ?? string.Empty).Trim();
                    if (string.IsNullOrWhiteSpace(text)) continue;
                    if (text.Length > 600) text = text[..600];

                    var geminiRole = string.Equals(turn?.Role, "user", StringComparison.OrdinalIgnoreCase)
                        ? "user"
                        : "model";

                    list.Add(new
                    {
                        role = geminiRole,
                        parts = new[] { new { text } }
                    });
                }
            }

            // Đảm bảo lượt cuối cùng là tin nhắn mới nhất của user
            list.Add(new
            {
                role = "user",
                parts = new[] { new { text = userMessage } }
            });

            return list;
        }

        private static GeminiAiResult? ParseGeminiResponse(string rawJson, string model)
        {
            using var doc = JsonDocument.Parse(rawJson);
            var root = doc.RootElement;

            if (!root.TryGetProperty("candidates", out var candidates) ||
                candidates.ValueKind != JsonValueKind.Array ||
                candidates.GetArrayLength() == 0)
            {
                return null;
            }

            var first = candidates[0];
            if (!first.TryGetProperty("content", out var content) ||
                !content.TryGetProperty("parts", out var parts) ||
                parts.ValueKind != JsonValueKind.Array ||
                parts.GetArrayLength() == 0)
            {
                return null;
            }

            var textPart = parts[0].TryGetProperty("text", out var tEl) ? tEl.GetString() : null;
            if (string.IsNullOrWhiteSpace(textPart))
            {
                return null;
            }

            // Bóc JSON structured output từ Gemini
            var cleaned = textPart.Trim();
            if (cleaned.StartsWith("```"))
            {
                var firstNewLine = cleaned.IndexOf('\n');
                if (firstNewLine > 0) cleaned = cleaned[(firstNewLine + 1)..];
                if (cleaned.EndsWith("```")) cleaned = cleaned[..^3];
                cleaned = cleaned.Trim();
            }

            try
            {
                var structured = JsonSerializer.Deserialize<StructuredSchemaDto>(cleaned, JsonOpts);
                if (structured != null && !string.IsNullOrWhiteSpace(structured.Reply))
                {
                    return new GeminiAiResult
                    {
                        Reply = structured.Reply.Trim(),
                        ProductIds = structured.ProductIds?.Distinct().Take(6).ToList() ?? new List<int>(),
                        QuickReplies = structured.QuickReplies?
                            .Where(q => !string.IsNullOrWhiteSpace(q))
                            .Select(q => q.Trim())
                            .Distinct()
                            .Take(4)
                            .ToList() ?? new List<string>(),
                        ModelUsed = model
                    };
                }
            }
            catch
            {
                // Nếu Gemini trả text thường thay vì JSON thì vẫn hiển thị mượt mà
                return new GeminiAiResult
                {
                    Reply = cleaned,
                    ModelUsed = model
                };
            }

            return null;
        }

        private sealed class StructuredSchemaDto
        {
            public string? Reply { get; set; }
            public List<int>? ProductIds { get; set; }
            public List<string>? QuickReplies { get; set; }
        }
    }
}
