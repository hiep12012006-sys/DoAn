using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using DoAn.Models;
using DoAn.Services;

namespace DoAn.Controllers
{
    [Route("api/chatbot")]
    [ApiController]
    public class ChatbotController : ControllerBase
    {
        private readonly DataContext _context;
        private readonly PromotionService _promo;
        private readonly GeminiChatService _gemini;
        private readonly IWebHostEnvironment _env;

        public ChatbotController(
            DataContext context,
            PromotionService promo,
            GeminiChatService gemini,
            IWebHostEnvironment env)
        {
            _context = context;
            _promo = promo;
            _gemini = gemini;
            _env = env;
        }

        public class ChatRequest
        {
            [StringLength(500)]
            public string Message { get; set; } = string.Empty;
            public List<GeminiChatTurn>? History { get; set; }
        }

        public class SaveApiKeyRequest
        {
            [Required]
            [StringLength(200)]
            public string ApiKey { get; set; } = string.Empty;
        }

        public class ChatProductDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string CategoryName { get; set; } = string.Empty;
            public string Unit { get; set; } = "Gói";
            public decimal OriginalPrice { get; set; }
            public decimal EffectivePrice { get; set; }
            public int DiscountPct { get; set; }
            public int Stock { get; set; }
            public bool IsLowStock { get; set; }
            public string Image { get; set; } = string.Empty;
            public string Url { get; set; } = string.Empty;
        }

        public class ChatResponse
        {
            public string Reply { get; set; } = string.Empty;
            public List<ChatProductDto> Products { get; set; } = new();
            public List<string> QuickReplies { get; set; } = new();
            public bool IsAiPowered { get; set; }
            public string? AiModel { get; set; }
        }

        private static readonly string[] DefaultQuickReplies =
        {
            "Có 100k mua gì?",
            "Gợi ý thực đơn tối nay",
            "Đang giảm giá gì?",
            "Mã voucher hôm nay",
            "Món nào rẻ nhất?"
        };

        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            return Ok(new
            {
                configured = _gemini.IsConfigured,
                isAdmin = User.IsInRole("Admin")
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("api-key")]
        public async Task<IActionResult> SaveApiKey([FromBody] SaveApiKeyRequest req)
        {
            var key = (req?.ApiKey ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(key) || key.Length < 20 || key.Any(char.IsWhiteSpace))
            {
                return BadRequest(new { success = false, message = "API Key không hợp lệ. Vui lòng dán đúng mã Google AI (AIza... hoặc AQ...)." });
            }

            try
            {
                var appSettingsPath = Path.Combine(_env.ContentRootPath, "appsettings.Local.json");
                JsonObject rootObj;
                if (System.IO.File.Exists(appSettingsPath))
                {
                    var existingJson = await System.IO.File.ReadAllTextAsync(appSettingsPath);
                    rootObj = JsonNode.Parse(existingJson) as JsonObject ?? new JsonObject();
                }
                else
                {
                    rootObj = new JsonObject();
                }

                if (rootObj["Gemini"] is not JsonObject geminiObj)
                {
                    geminiObj = new JsonObject();
                    rootObj["Gemini"] = geminiObj;
                }

                geminiObj["ApiKey"] = key;
                if (geminiObj["Model"] == null)
                {
                    geminiObj["Model"] = "gemini-3.5-flash";
                }

                var formatted = rootObj.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
                await System.IO.File.WriteAllTextAsync(appSettingsPath, formatted, Encoding.UTF8);

                return Ok(new { success = true, message = "Đã lưu Google Gemini API Key thành công! Trợ lý AI đã sẵn sàng hoạt động." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Không thể lưu API Key: " + ex.Message });
            }
        }

        [HttpPost("ask")]
        [EnableRateLimiting("chatbot")]
        public async Task<IActionResult> Ask([FromBody] ChatRequest request)
        {
            var raw = (request?.Message ?? string.Empty).Trim();
            if (raw.Length > 500) raw = raw[..500];
            if (string.IsNullOrWhiteSpace(raw))
            {
                return Ok(new ChatResponse
                {
                    Reply = "Bạn cần mình tìm sản phẩm, tư vấn nấu ăn, gợi ý theo ngân sách hay kiểm tra đơn hàng gì ạ?",
                    QuickReplies = DefaultQuickReplies.ToList(),
                    IsAiPowered = _gemini.IsConfigured
                });
            }

            // Ưu tiên gọi Google Gemini AI nếu đã cấu hình API Key
            if (_gemini.IsConfigured)
            {
                var aiResponse = await TryAskGeminiAiAsync(raw, request?.History);
                if (aiResponse != null)
                {
                    return Ok(aiResponse);
                }
            }

            // Dự phòng thông minh trên CSDL SQL khi chưa dán API Key hoặc mất mạng
            return await AskRuleBasedFallbackAsync(raw);
        }

        private async Task<ChatResponse?> TryAskGeminiAiAsync(string rawMessage, List<GeminiChatTurn>? history)
        {
            var promoMap = await _promo.GetActiveSalesAsync();
            var allProducts = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.Category == null || p.Category.IsActive)
                .ToListAsync();

            var dtoMap = allProducts.ToDictionary(p => p.ProductID, p => MapToDto(p, promoMap));

            // Chọn tối đa 80 sản phẩm liên quan + đang giảm giá + tiêu biểu để ngữ cảnh nhanh, chính xác
            var normQuery = NormalizeText(rawMessage);
            var queryTokens = normQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Where(t => t.Length >= 2)
                .ToList();

            var prioritizedProducts = allProducts
                .Select(p =>
                {
                    var dto = dtoMap[p.ProductID];
                    var normName = NormalizeText(p.ProductName);
                    var normCat = NormalizeText(p.Category?.CategoryName);
                    int matchScore = queryTokens.Count(t => normName.Contains(t) || normCat.Contains(t));
                    return (Product: p, Dto: dto, Score: matchScore);
                })
                .OrderByDescending(x => x.Score)
                .ThenByDescending(x => x.Dto.Stock > 0)
                .ThenByDescending(x => x.Dto.DiscountPct)
                .ThenBy(x => x.Dto.EffectivePrice)
                .Take(80)
                .ToList();

            var sb = new StringBuilder();
            sb.AppendLine($"DANH SÁCH SẢN PHẨM HIỆN CÓ ({prioritizedProducts.Count}/{allProducts.Count} món):");
            foreach (var item in prioritizedProducts)
            {
                var d = item.Dto;
                var saleNote = d.DiscountPct > 0 ? $" (Giá gốc {d.OriginalPrice:N0}₫, GIẢM {d.DiscountPct}%)" : "";
                var stockNote = d.Stock > 0 ? $"Còn {d.Stock} {d.Unit}" : "HẾT HÀNG";
                sb.AppendLine($"- ID={d.Id} | {d.Name} | Nhóm: {d.CategoryName} | Giá bán: {d.EffectivePrice:N0}₫/{d.Unit}{saleNote} | {stockNote}");
            }

            var now = DateTime.Now;
            var activeVouchers = await _context.Vouchers
                .AsNoTracking()
                .Where(v => v.IsActive
                            && (!v.StartDate.HasValue || v.StartDate <= now)
                            && (!v.EndDate.HasValue || v.EndDate >= now)
                            && v.RemainingQuantity > 0)
                .OrderBy(v => v.EndDate)
                .Take(8)
                .ToListAsync();

            if (activeVouchers.Any())
            {
                sb.AppendLine();
                sb.AppendLine("MÃ VOUCHER ĐANG HIỆU LỰC:");
                foreach (var v in activeVouchers)
                {
                    var disc = string.Equals(v.DiscountType, "PERCENT", StringComparison.OrdinalIgnoreCase)
                        ? $"Giảm {v.DiscountValue:0}%"
                        : $"Giảm {v.DiscountValue:N0}₫";
                    var vType = string.Equals(v.VoucherType, "SHIPPING", StringComparison.OrdinalIgnoreCase) ? "Freeship" : "Giảm tiền hàng";
                    var minOrd = v.MinOrderAmount > 0 ? $"đơn tối thiểu {v.MinOrderAmount:N0}₫" : "mọi đơn hàng";
                    sb.AppendLine($"- Mã [{v.Code}] ({vType}): {disc}, áp dụng cho {minOrd}, còn {v.RemainingQuantity} lượt");
                }
            }

            // Ngữ cảnh đơn hàng của tài khoản đang đăng nhập (bảo mật đúng quyền sở hữu)
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(userIdClaim, out int currentUserId);
            if (currentUserId > 0)
            {
                var recentOrders = await _context.Orders
                    .AsNoTracking()
                    .Where(o => o.UserID == currentUserId)
                    .OrderByDescending(o => o.OrderDate)
                    .Take(5)
                    .ToListAsync();

                sb.AppendLine();
                if (recentOrders.Any())
                {
                    sb.AppendLine("ĐƠN HÀNG GẦN ĐÂY CỦA KHÁCH ĐANG CHAT:");
                    foreach (var o in recentOrders)
                    {
                        sb.AppendLine($"- Mã đơn #{o.OrderCode} | Ngày đặt: {o.OrderDate:dd/MM/yyyy HH:mm} | Trạng thái: {o.Status} | Tổng tiền: {o.TotalAmount:N0}₫");
                    }
                }
                else
                {
                    sb.AppendLine("KHÁCH ĐANG CHAT: Đã đăng nhập nhưng chưa có đơn hàng nào.");
                }
            }
            else
            {
                sb.AppendLine();
                sb.AppendLine("KHÁCH ĐANG CHAT: Chưa đăng nhập tài khoản (nếu khách hỏi tra cứu đơn hàng cá nhân, hãy nhắc khách đăng nhập).");
            }

            var aiResult = await _gemini.AskAsync(rawMessage, history, sb.ToString(), HttpContext.RequestAborted);
            if (aiResult == null)
            {
                return null;
            }

            var suggestedProducts = new List<ChatProductDto>();
            foreach (var pid in aiResult.ProductIds)
            {
                if (dtoMap.TryGetValue(pid, out var dto))
                {
                    suggestedProducts.Add(dto);
                }
            }

            return new ChatResponse
            {
                Reply = aiResult.Reply,
                Products = suggestedProducts,
                QuickReplies = aiResult.QuickReplies.Any() ? aiResult.QuickReplies : DefaultQuickReplies.ToList(),
                IsAiPowered = true,
                AiModel = aiResult.ModelUsed
            };
        }

        private async Task<IActionResult> AskRuleBasedFallbackAsync(string raw)
        {

            // Chuẩn hóa: lowercase + bỏ dấu tiếng Việt để bắt được cả câu gõ không dấu
            // (vd: "co 100k mua gi", "mi hao hao", "re nhat")
            var msg = NormalizeText(raw);

            // 1. Chào hỏi
            if (IsGreeting(msg))
            {
                return Ok(new ChatResponse
                {
                    Reply = "Xin chào bạn! Mình là trợ lý mua sắm 24/7 của TapHoa247. Mình có thể giúp bạn:\n• Tìm sản phẩm, kiểm tra giá & tồn kho thực tế\n• Mua sắm theo ngân sách & gợi ý tiết kiệm\n• Gợi ý thực đơn & lọc theo nhu cầu\n• So sánh món rẻ nhất / đắt nhất theo loại\n• Nhắc sản phẩm sắp hết hàng & tra cứu đơn",
                    QuickReplies = DefaultQuickReplies.ToList()
                });
            }

            // 2. Tra cứu đơn hàng
            var orderCodeMatch = Regex.Match(raw, @"\b(DH[A-Za-z0-9]+)\b", RegexOptions.IgnoreCase);
            if (orderCodeMatch.Success || ContainsAny(msg, "đơn hàng", "kiểm tra đơn", "trạng thái đơn", "đơn của tôi", "lịch sử mua"))
            {
                return Ok(await HandleOrderQueryAsync(orderCodeMatch.Success ? orderCodeMatch.Groups[1].Value : null));
            }

            // 3. Nhắc nhở sản phẩm sắp hết hàng
            if (ContainsAny(msg, "sắp hết", "còn ít", "gần hết", "khan hàng", "ít hàng"))
            {
                return Ok(await HandleLowStockQueryAsync());
            }

            // 4. Hỏi mã giảm giá / Voucher
            if (ContainsAny(msg, "voucher", "mã giảm", "coupon", "mã khuyến mãi", "mã ưu đãi"))
            {
                return Ok(await HandleVoucherQueryAsync());
            }

            // Ngân sách được trích 1 lần và truyền xuống các nhánh bên dưới
            // để kết hợp được câu kiểu "mì gói nào rẻ nhất dưới 20k",
            // "thực đơn bữa sáng dưới 50k", "tiết kiệm dưới 100k"...
            var budget = ExtractBudget(msg);

            // 5. Biết cái nào rẻ, đắt (kèm lọc theo ngân sách nếu có)
            if (ContainsAny(msg, "rẻ nhất", "giá thấp nhất", "đắt nhất", "mắc nhất", "giá cao nhất", "cái nào rẻ", "cái nào đắt", "loại nào rẻ", "loại nào đắt", "so sánh giá"))
            {
                return Ok(await HandlePriceRankQueryAsync(msg, budget));
            }

            // 6. Gợi ý thực đơn (kèm lọc theo ngân sách nếu có)
            if (ContainsAny(msg, "thực đơn", "hôm nay ăn gì", "ăn gì", "nấu gì", "bữa sáng", "bữa trưa", "bữa tối", "nấu cơm", "nấu ăn tối"))
            {
                return Ok(await HandleMenuSuggestionAsync(msg, budget));
            }

            // 7. Mua sắm theo ngân sách (có số tiền: 100k, 50.000đ, dưới 30k...)
            if (budget.HasValue)
            {
                bool isMaxFilter = ContainsAny(msg, "dưới", "tối đa", "không quá", "rẻ hơn", "ít hơn");
                return Ok(await HandleBudgetQueryAsync(budget.Value, isMaxFilter, msg));
            }

            // 8. Tiết kiệm tiền
            if (ContainsAny(msg, "tiết kiệm", "săn sale", "mua sao cho rẻ", "giá hời", "ưu đãi nhất"))
            {
                return Ok(await HandleSaveMoneyQueryAsync());
            }

            // 9. Khuyến mãi / Flash Sale
            if (ContainsAny(msg, "khuyến mãi", "giảm giá", "flash sale", "đang sale", "sale"))
            {
                return Ok(await HandlePromotionQueryAsync());
            }

            // 10. Lọc sản phẩm theo nhu cầu
            var needResult = await TryHandleNeedFilterAsync(msg);
            if (needResult != null)
            {
                return Ok(needResult);
            }

            // 11. Giao hàng / Hỗ trợ 24/7
            if (ContainsAny(msg, "giao hàng", "vận chuyển", "phí ship", "free ship", "freeship", "bao lâu nhận"))
            {
                return Ok(new ChatResponse
                {
                    Reply = "Chính sách giao hàng tại TapHoa247:\n• Miễn phí vận chuyển cho đơn từ 200.000₫ trong bán kính 3km.\n• Giao nhanh trong ngày (khung giờ 6:30 – 21:30).\n• Hỗ trợ thanh toán tiền mặt (COD) hoặc chuyển khoản.",
                    QuickReplies = DefaultQuickReplies.ToList()
                });
            }

            if (ContainsAny(msg, "giờ mở cửa", "mấy giờ", "liên hệ", "hotline", "địa chỉ", "đổi trả", "thanh toán", "hỗ trợ"))
            {
                return Ok(new ChatResponse
                {
                    Reply = "Hỗ trợ khách hàng 24/7 — TapHoa247:\n• Giờ giao hàng: 6:30 – 21:30 mỗi ngày (đặt hàng online 24/7).\n• Thanh toán: Tiền mặt (COD) hoặc chuyển khoản.\n• Đổi trả miễn phí trong 24h nếu hàng lỗi hoặc giao nhầm.",
                    QuickReplies = DefaultQuickReplies.ToList()
                });
            }

            // 12. Tìm kiếm & tư vấn sản phẩm chính xác theo thời gian thực
            return Ok(await HandleProductSearchAsync(raw));
        }

        // ─── 1. Nhắc nhở sản phẩm sắp hết ────────────────────────────────────────
        private async Task<ChatResponse> HandleLowStockQueryAsync()
        {
            var promoMap = await _promo.GetActiveSalesAsync();
            var totalLowStock = await _context.Products
                .AsNoTracking()
                .CountAsync(p => p.StockQuantity > 0 && p.StockQuantity <= 20 && (p.Category == null || p.Category.IsActive));
            var lowStock = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.StockQuantity > 0 && p.StockQuantity <= 20 && (p.Category == null || p.Category.IsActive))
                .OrderBy(p => p.StockQuantity)
                .Take(6)
                .ToListAsync();

            if (!lowStock.Any())
            {
                var lowest = await _context.Products
                    .AsNoTracking()
                    .Include(p => p.Category)
                    .Where(p => p.StockQuantity > 0 && (p.Category == null || p.Category.IsActive))
                    .OrderBy(p => p.StockQuantity)
                    .Take(5)
                    .ToListAsync();

                return new ChatResponse
                {
                    Reply = "Hiện tại các mặt hàng tại cửa hàng đều còn số lượng khá dồi dào! Dưới đây là vài món có tồn kho thấp nhất nếu bạn muốn mua dự trữ:",
                    Products = lowest.Select(p => MapToDto(p, promoMap)).ToList(),
                    QuickReplies = DefaultQuickReplies.ToList()
                };
            }

            return new ChatResponse
            {
                Reply = $"⚠️ Hiện có {totalLowStock} sản phẩm sắp hết hàng (tồn ≤ 20), bạn nên đặt sớm kẻo hết nhé:",
                Products = lowStock.Select(p => MapToDto(p, promoMap)).ToList(),
                QuickReplies = new List<string> { "Đang giảm giá gì?", "Có 100k mua gì?" }
            };
        }

        // ─── 2. Mua sắm theo ngân sách ───────────────────────────────────────────
        private async Task<ChatResponse> HandleBudgetQueryAsync(decimal budget, bool isMaxFilter, string msg)
        {
            var promoMap = await _promo.GetActiveSalesAsync();
            var allProducts = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.StockQuantity > 0 && (p.Category == null || p.Category.IsActive))
                .ToListAsync();

            var candidates = allProducts
                .Select(p => MapToDto(p, promoMap))
                .Where(dto => dto.EffectivePrice > 0 && dto.EffectivePrice <= budget)
                .ToList();

            var matchedCat = FindCategoryInMessage(msg, allProducts);
            if (!string.IsNullOrEmpty(matchedCat))
            {
                candidates = candidates
                    .Where(c => string.Equals(c.CategoryName, matchedCat, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!candidates.Any())
            {
                var cheapest = allProducts.Select(p => MapToDto(p, promoMap))
                    .OrderBy(p => p.EffectivePrice)
                    .Take(4)
                    .ToList();

                return new ChatResponse
                {
                    Reply = $"Với mức {budget:N0}₫ hiện chưa có sản phẩm phù hợp{(string.IsNullOrEmpty(matchedCat) ? "" : $" trong nhóm {matchedCat}")}. Dưới đây là các món có giá mềm nhất tại shop:",
                    Products = cheapest,
                    QuickReplies = DefaultQuickReplies.ToList()
                };
            }

            if (isMaxFilter)
            {
                var filtered = candidates
                    .OrderByDescending(c => c.DiscountPct > 0)
                    .ThenBy(c => c.EffectivePrice)
                    .Take(6)
                    .ToList();

                return new ChatResponse
                {
                    Reply = $"Các sản phẩm có giá từ {budget:N0}₫ trở xuống{(string.IsNullOrEmpty(matchedCat) ? "" : $" ({matchedCat})")}:",
                    Products = filtered,
                    QuickReplies = new List<string> { "Có 100k mua gì?", "Tiết kiệm tiền", "Món nào rẻ nhất?" }
                };
            }

            var ordered = candidates
                .OrderByDescending(c => c.DiscountPct)
                .ThenBy(c => c.EffectivePrice)
                .ToList();

            var combo = new List<ChatProductDto>();
            var usedCategories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            decimal sum = 0;

            foreach (var item in ordered)
            {
                if (combo.Count >= 6) break;
                if (!usedCategories.Contains(item.CategoryName) && sum + item.EffectivePrice <= budget)
                {
                    combo.Add(item);
                    usedCategories.Add(item.CategoryName);
                    sum += item.EffectivePrice;
                }
            }

            foreach (var item in ordered)
            {
                if (combo.Count >= 6) break;
                if (combo.All(x => x.Id != item.Id) && sum + item.EffectivePrice <= budget)
                {
                    combo.Add(item);
                    sum += item.EffectivePrice;
                }
            }

            decimal remain = budget - sum;
            return new ChatResponse
            {
                Reply = $"Với ngân sách {budget:N0}₫, mình gợi ý combo {combo.Count} món thiết yếu:\n• Tổng tạm tính: {sum:N0}₫\n• Còn dư: {remain:N0}₫\nBạn có thể bấm \"+ Thêm tất cả\" hoặc chọn từng món bên dưới:",
                Products = combo,
                QuickReplies = new List<string> { "Tiết kiệm tiền", "Mã giảm giá", "Gợi ý thực đơn" }
            };
        }

        // ─── 3. Tiết kiệm tiền ───────────────────────────────────────────────────
        private async Task<ChatResponse> HandleSaveMoneyQueryAsync()
        {
            var promoMap = await _promo.GetActiveSalesAsync();
            var now = DateTime.Now;

            // Ưu tiên voucher % trước (giá trị % và tiền không sắp xếp chung 1 cột được),
            // trong mỗi nhóm mới xếp theo giá trị giảm.
            var activeVouchers = await _context.Vouchers
                .AsNoTracking()
                .Where(v => v.IsActive
                            && (!v.StartDate.HasValue || v.StartDate <= now)
                            && (!v.EndDate.HasValue || v.EndDate >= now)
                            && v.RemainingQuantity > 0)
                .OrderByDescending(v => v.DiscountType == "PERCENT")
                .ThenByDescending(v => v.DiscountValue)
                .Take(3)
                .ToListAsync();

            var allInStock = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.StockQuantity > 0 && (p.Category == null || p.Category.IsActive))
                .ToListAsync();

            var bestDeals = allInStock
                .Select(p => MapToDto(p, promoMap))
                .OrderByDescending(d => d.DiscountPct)
                .ThenBy(d => d.EffectivePrice)
                .Take(5)
                .ToList();

            var voucherText = activeVouchers.Any()
                ? "\n\n🎟️ Mã giảm giá nên dùng khi thanh toán:\n" + string.Join("\n", activeVouchers.Select(v =>
                    $"• [{v.Code}] giảm {(string.Equals(v.DiscountType, "PERCENT", StringComparison.OrdinalIgnoreCase) ? $"{v.DiscountValue:0}%" : $"{v.DiscountValue:N0}₫")}" +
                    (string.Equals(v.VoucherType, "SHIPPING", StringComparison.OrdinalIgnoreCase) ? " phí giao hàng" : "") +
                    (v.MaxDiscount.HasValue && v.MaxDiscount > 0 ? $" (tối đa {v.MaxDiscount.Value:N0}₫)" : "") +
                    (v.MinOrderAmount > 0 ? $" (đơn từ {v.MinOrderAmount:N0}₫)" : "")))
                : "";

            return new ChatResponse
            {
                Reply = $"💡 Mẹo mua sắm tiết kiệm tại shop:\n• Đơn từ 200.000₫ được miễn phí giao hàng trong 3km.\n• Chọn ngay các món đang giảm giá sâu dưới đây:{voucherText}",
                Products = bestDeals,
                QuickReplies = new List<string> { "Có 100k mua gì?", "Món nào rẻ nhất?", "Đang giảm giá gì?" }
            };
        }

        // ─── 4. Gợi ý thực đơn ───────────────────────────────────────────────────
        private async Task<ChatResponse> HandleMenuSuggestionAsync(string msg, decimal? budget = null)
        {
            var promoMap = await _promo.GetActiveSalesAsync();
            var products = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.StockQuantity > 0 && (p.Category == null || p.Category.IsActive))
                .ToListAsync();

            string menuTitle;
            string[] targetCategories;

            if (ContainsAny(msg, "sáng", "nhanh"))
            {
                menuTitle = "Thực đơn Bữa Sáng nhanh gọn (Mì + Sữa/Nước)";
                targetCategories = new[] { "Mì gói", "Sữa", "Bánh kẹo" };
            }
            else if (ContainsAny(msg, "vặt", "xem phim", "liên hoan", "chiều"))
            {
                menuTitle = "Thực đơn Ăn Vặt / Tụ tập bạn bè";
                targetCategories = new[] { "Ăn vặt", "Bánh kẹo", "Nước giải khát" };
            }
            else
            {
                menuTitle = "Gợi ý Thực đơn Bữa Cơm / Nấu ăn tại nhà";
                targetCategories = new[] { "Gia vị", "Mì gói", "Nước giải khát" };
            }

            // Khớp danh mục theo tên thực tế trong DB (bỏ dấu, chấp nhận chứa một phần)
            // thay vì so khớp nguyên văn dễ vỡ khi đổi tên danh mục.
            var categoryNames = products
                .Select(p => p.Category?.CategoryName)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Select(c => c!)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var picked = new List<ChatProductDto>();
            foreach (var term in targetCategories)
            {
                var cat = MatchCategoryName(categoryNames, term);
                if (cat == null) continue;

                var catItems = products
                    .Where(p => p.Category != null && string.Equals(p.Category.CategoryName, cat, StringComparison.OrdinalIgnoreCase))
                    .Select(p => MapToDto(p, promoMap))
                    .Where(d => !budget.HasValue || d.EffectivePrice <= budget.Value)
                    .OrderByDescending(d => d.DiscountPct > 0)
                    .ThenBy(d => d.EffectivePrice)
                    .Take(2)
                    .ToList();
                picked.AddRange(catItems);
            }

            if (!picked.Any())
            {
                picked = products.Select(p => MapToDto(p, promoMap))
                    .Where(d => !budget.HasValue || d.EffectivePrice <= budget.Value)
                    .Take(5).ToList();
            }

            var displayed = picked.Take(6).ToList();
            decimal total = displayed.Sum(x => x.EffectivePrice);
            var budgetText = budget.HasValue ? $" (ngân sách ≤ {budget.Value:N0}₫)" : "";
            return new ChatResponse
            {
                Reply = $"🍽️ {menuTitle}{budgetText}:\nTổng chi phí ước tính cho combo gợi ý: {total:N0}₫.\nBạn có thể tùy chọn thêm bớt món ngay bên dưới:",
                Products = displayed,
                QuickReplies = new List<string> { "Thực đơn bữa sáng", "Thực đơn ăn vặt", "Có 100k mua gì?" }
            };
        }

        // ─── 5. Rẻ nhất / Đắt nhất theo sản phẩm, dòng, danh mục ─────────────────
        private async Task<ChatResponse> HandlePriceRankQueryAsync(string msg, decimal? budget = null)
        {
            var promoMap = await _promo.GetActiveSalesAsync();
            var products = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.StockQuantity > 0 && (p.Category == null || p.Category.IsActive))
                .ToListAsync();

            var matchedCat = FindCategoryInMessage(msg, products);
            var scopeLabel = string.IsNullOrEmpty(matchedCat) ? "toàn cửa hàng" : $"nhóm {matchedCat}";

            IEnumerable<Products> scoped = products;
            if (!string.IsNullOrEmpty(matchedCat))
            {
                scoped = products.Where(p => p.Category != null && p.Category.CategoryName.Equals(matchedCat, StringComparison.OrdinalIgnoreCase));
            }
            else
            {
                var kw = ExtractKeyword(msg, extraStopWords: new[] { "rẻ nhất", "đắt nhất", "mắc nhất", "giá thấp nhất", "giá cao nhất", "cái nào", "loại nào", "dòng nào", "so sánh", "rẻ", "đắt", "mắc", "nhất" });
                if (!string.IsNullOrWhiteSpace(kw))
                {
                    var kwNorm = NormalizeText(kw);
                    var matchedByKw = products.Where(p => NormalizeText(p.ProductName).Contains(kwNorm)).ToList();
                    if (matchedByKw.Any())
                    {
                        scoped = matchedByKw;
                        scopeLabel = $"dòng \"{kw}\"";
                    }
                }
            }

            var dtos = scoped.Select(p => MapToDto(p, promoMap)).ToList();
            if (!dtos.Any())
            {
                return new ChatResponse
                {
                    Reply = "Hiện chưa có sản phẩm phù hợp để so sánh giá.",
                    QuickReplies = DefaultQuickReplies.ToList()
                };
            }

            // Kết hợp ngân sách: "mì gói nào rẻ nhất dưới 20k" -> chỉ xét món ≤ ngân sách
            if (budget.HasValue)
            {
                var withinBudget = dtos.Where(d => d.EffectivePrice > 0 && d.EffectivePrice <= budget.Value).ToList();
                if (!withinBudget.Any())
                {
                    var cheapestOverall = dtos.OrderBy(d => d.EffectivePrice).First();
                    return new ChatResponse
                    {
                        Reply = $"Trong {scopeLabel} không có món nào ≤ {budget.Value:N0}₫. Món rẻ nhất hiện có là {cheapestOverall.Name} ({cheapestOverall.EffectivePrice:N0}₫):",
                        Products = new List<ChatProductDto> { cheapestOverall },
                        QuickReplies = new List<string> { "Món nào rẻ nhất?", "Có 100k mua gì?", "Tiết kiệm tiền" }
                    };
                }
                dtos = withinBudget;
                scopeLabel += $" (giá ≤ {budget.Value:N0}₫)";
            }

            bool askCheap = ContainsAny(msg, "rẻ", "thấp", "bình dân");
            bool askExpensive = ContainsAny(msg, "đắt", "mắc", "cao");

            if (askCheap && askExpensive)
            {
                var cheapest = dtos.OrderBy(d => d.EffectivePrice).First();
                var priciest = dtos.OrderByDescending(d => d.EffectivePrice).First();
                var pair = cheapest.Id == priciest.Id ? new List<ChatProductDto> { cheapest } : new List<ChatProductDto> { cheapest, priciest };
                return new ChatResponse
                {
                    Reply = $"📊 So sánh giá trong {scopeLabel}:\n• Rẻ nhất: {cheapest.Name} ({cheapest.EffectivePrice:N0}₫)\n• Đắt nhất: {priciest.Name} ({priciest.EffectivePrice:N0}₫)",
                    Products = pair,
                    QuickReplies = new List<string> { "Mì gói nào rẻ nhất?", "Nước giải khát đắt nhất", "Tiết kiệm tiền" }
                };
            }

            if (askExpensive && !askCheap)
            {
                var topExpensive = dtos.OrderByDescending(d => d.EffectivePrice).Take(5).ToList();
                return new ChatResponse
                {
                    Reply = $"💎 Top sản phẩm giá cao nhất trong {scopeLabel} (tính theo giá thực tế hiện tại):",
                    Products = topExpensive,
                    QuickReplies = new List<string> { "Món nào rẻ nhất?", "Đang giảm giá gì?" }
                };
            }

            var topCheap = dtos.OrderBy(d => d.EffectivePrice).Take(5).ToList();
            return new ChatResponse
            {
                Reply = $"🏷️ Top sản phẩm giá rẻ nhất trong {scopeLabel} (đã tính cả giá Sale nếu có):",
                Products = topCheap,
                QuickReplies = new List<string> { "Món nào đắt nhất?", "Tiết kiệm tiền", "Có 50k mua gì?" }
            };
        }

        // ─── 6. Lọc sản phẩm theo nhu cầu ────────────────────────────────────────
        private async Task<ChatResponse?> TryHandleNeedFilterAsync(string msg)
        {
            // Chỉ giữ "từ khóa lõi" của danh mục, tên thật lấy từ DB ở dưới
            // để không vỡ khi danh mục được đổi tên trong Admin.
            string? categoryTerm = null;
            string? needLabel = null;

            if (ContainsAny(msg, "giặt", "rửa chén", "lau nhà", "vệ sinh nhà", "tẩy rửa", "hóa phẩm"))
            {
                categoryTerm = "Hóa phẩm";
                needLabel = "vệ sinh & giặt giũ gia đình";
            }
            else if (ContainsAny(msg, "tắm", "gội", "đánh răng", "cá nhân", "khăn giấy", "vệ sinh cá nhân"))
            {
                categoryTerm = "cá nhân";
                needLabel = "chăm sóc cá nhân";
            }
            else if (ContainsAny(msg, "nấu ăn", "gia vị", "làm bếp", "nêm", "đồ khô"))
            {
                categoryTerm = "Gia vị";
                needLabel = "nấu ăn & gia vị";
            }
            else if (ContainsAny(msg, "giải khát", "khát nước", "đồ uống", "nước uống"))
            {
                categoryTerm = "Nước giải khát";
                needLabel = "giải khát";
            }
            else if (ContainsAny(msg, "ăn vặt", "nhâm nhi", "buồn miệng"))
            {
                categoryTerm = "Ăn vặt";
                needLabel = "ăn vặt";
            }
            else if (ContainsAny(msg, "đồ gia dụng", "gia dụng", "dụng cụ nhà"))
            {
                categoryTerm = "gia dụng";
                needLabel = "đồ gia dụng";
            }

            if (categoryTerm == null) return null;

            var categoryNames = await _context.Categories
                .AsNoTracking()
                .Select(c => c.CategoryName)
                .ToListAsync();
            var targetCategory = MatchCategoryName(categoryNames, categoryTerm);
            if (targetCategory == null) return null;

            var promoMap = await _promo.GetActiveSalesAsync();
            var list = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.StockQuantity > 0 && p.Category != null && p.Category.IsActive && p.Category.CategoryName == targetCategory)
                .ToListAsync();

            if (!list.Any()) return null;

            // Xếp theo % giảm giá rồi giá thực tế, thay vì thứ tự DB tùy ý như trước
            var dtos = list
                .Select(p => MapToDto(p, promoMap))
                .OrderByDescending(d => d.DiscountPct)
                .ThenBy(d => d.EffectivePrice)
                .Take(6)
                .ToList();

            return new ChatResponse
            {
                Reply = $"Sản phẩm phù hợp nhu cầu {needLabel} (nhóm {targetCategory}):",
                Products = dtos,
                QuickReplies = new List<string> { $"{targetCategory} nào rẻ nhất?", "Đang giảm giá gì?", "Có 100k mua gì?" }
            };
        }

        // ─── Tra cứu đơn hàng, Voucher, Khuyến mãi, Tìm kiếm SP ─────────────────
        private async Task<ChatResponse> HandleOrderQueryAsync(string? orderCode)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(userIdClaim, out int currentUserId);

            if (!string.IsNullOrEmpty(orderCode))
            {
                var order = await _context.Orders
                    .AsNoTracking()
                    .FirstOrDefaultAsync(o => o.OrderCode.ToLower() == orderCode.ToLower());

                // Chỉ chủ đơn / Admin / Staff được xem thông tin. Người khác (kể cả chưa
                // đăng nhập) nhận đúng câu trả lời như khi đơn không tồn tại, tránh lộ
                // trạng thái đơn và làm oracle để dò mã đơn.
                bool canView = order != null && currentUserId != 0
                    && (order.UserID == currentUserId || User.IsInRole("Admin") || User.IsInRole("Staff"));

                if (!canView || order == null)
                {
                    return new ChatResponse
                    {
                        Reply = $"Mình không tìm thấy đơn hàng có mã #{orderCode.ToUpper()}. Bạn kiểm tra lại mã đơn hoặc đăng nhập đúng tài khoản đã đặt hàng giúp mình nhé!",
                        QuickReplies = DefaultQuickReplies.ToList()
                    };
                }

                return new ChatResponse
                {
                    Reply = $"Thông tin đơn #{order.OrderCode}:\n• Ngày đặt: {order.OrderDate:dd/MM/yyyy HH:mm}\n• Trạng thái: {order.Status}\n• Tổng tiền: {order.TotalAmount:N0}₫",
                    QuickReplies = DefaultQuickReplies.ToList()
                };
            }

            if (currentUserId == 0)
            {
                return new ChatResponse
                {
                    Reply = "Bạn vui lòng đăng nhập tài khoản để mình kiểm tra đơn hàng, hoặc nhắn kèm mã đơn (ví dụ: DH261128123456) nhé!",
                    QuickReplies = DefaultQuickReplies.ToList()
                };
            }

            var recentOrders = await _context.Orders
                .AsNoTracking()
                .Where(o => o.UserID == currentUserId)
                .OrderByDescending(o => o.OrderDate)
                .Take(3)
                .ToListAsync();

            if (!recentOrders.Any())
            {
                return new ChatResponse
                {
                    Reply = "Tài khoản của bạn hiện chưa có đơn hàng nào. Mời bạn dạo xem các sản phẩm đang giảm giá nhé!",
                    QuickReplies = DefaultQuickReplies.ToList()
                };
            }

            var lines = recentOrders.Select(o =>
                $"• #{o.OrderCode} ({o.OrderDate:dd/MM}): {o.Status} — {o.TotalAmount:N0}₫");

            return new ChatResponse
            {
                Reply = "3 đơn hàng gần nhất của bạn:\n" + string.Join("\n", lines),
                QuickReplies = DefaultQuickReplies.ToList()
            };
        }

        private async Task<ChatResponse> HandleVoucherQueryAsync()
        {
            var now = DateTime.Now;
            var vouchers = await _context.Vouchers
                .AsNoTracking()
                .Where(v => v.IsActive
                            && (!v.StartDate.HasValue || v.StartDate <= now)
                            && (!v.EndDate.HasValue || v.EndDate >= now)
                            && v.RemainingQuantity > 0)
                .OrderBy(v => v.EndDate)
                .Take(5)
                .ToListAsync();

            if (!vouchers.Any())
            {
                return new ChatResponse
                {
                    Reply = "Hiện tại chưa có mã voucher nào đang mở. Bạn có thể xem các sản phẩm đang Flash Sale trực tiếp nhé!",
                    QuickReplies = DefaultQuickReplies.ToList()
                };
            }

            var lines = vouchers.Select(v =>
            {
                var discText = string.Equals(v.DiscountType, "PERCENT", StringComparison.OrdinalIgnoreCase)
                    ? $"Giảm {v.DiscountValue:0}%"
                    : $"Giảm {v.DiscountValue:N0}₫";
                var minOrder = v.MinOrderAmount > 0 ? $" (đơn từ {v.MinOrderAmount:N0}₫)" : "";
                var maxText = v.MaxDiscount.HasValue && v.MaxDiscount > 0 ? $" (tối đa {v.MaxDiscount.Value:N0}₫)" : "";
                var shipText = string.Equals(v.VoucherType, "SHIPPING", StringComparison.OrdinalIgnoreCase) ? " phí giao hàng" : "";
                var hsd = v.EndDate.HasValue ? $" — HSD {v.EndDate.Value:dd/MM/yyyy}" : "";
                return $"• Mã [{v.Code}]: {discText}{shipText}{maxText}{minOrder}{hsd}";
            });

            return new ChatResponse
            {
                Reply = "Các mã giảm giá đang áp dụng tại cửa hàng:\n" + string.Join("\n", lines) + "\nBạn nhập mã ở bước Thanh toán để được giảm nhé!",
                QuickReplies = DefaultQuickReplies.ToList()
            };
        }

        private async Task<ChatResponse> HandlePromotionQueryAsync()
        {
            var promoMap = await _promo.GetActiveSalesAsync();
            if (!promoMap.Any())
            {
                return new ChatResponse
                {
                    Reply = "Hiện chưa có sản phẩm nào trong chương trình Flash Sale, nhưng bạn vẫn có thể kiểm tra mã giảm giá hoặc tìm món giá rẻ nhé!",
                    QuickReplies = new List<string> { "Mã giảm giá", "Món nào rẻ nhất?", "Có 100k mua gì?" }
                };
            }

            var promoIds = promoMap.Keys.ToList();
            var products = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => promoIds.Contains(p.ProductID) && p.StockQuantity > 0 && (p.Category == null || p.Category.IsActive))
                .ToListAsync();

            // Đếm đúng số món đang khuyến mãi còn hàng + xếp theo % giảm sâu nhất
            var dtos = products
                .Select(p => MapToDto(p, promoMap))
                .OrderByDescending(d => d.DiscountPct)
                .ThenBy(d => d.EffectivePrice)
                .Take(5)
                .ToList();

            return new ChatResponse
            {
                Reply = $"🔥 Hiện cửa hàng đang có {products.Count} sản phẩm khuyến mãi giá tốt (hiển thị {dtos.Count} món giảm sâu nhất):",
                Products = dtos,
                QuickReplies = new List<string> { "Tiết kiệm tiền", "Mã giảm giá", "Có 100k mua gì?" }
            };
        }

        private async Task<ChatResponse> HandleProductSearchAsync(string rawQuery)
        {
            var keyword = ExtractKeyword(rawQuery);
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return new ChatResponse
                {
                    Reply = "Mình chưa rõ sản phẩm bạn đang tìm. Bạn thử gõ tên món (ví dụ: dầu ăn, mì hảo hảo, coca, sữa...) hoặc chọn gợi ý bên dưới nhé!",
                    QuickReplies = DefaultQuickReplies.ToList()
                };
            }

            var kwLower = keyword.ToLowerInvariant();
            var matches = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => (p.Category == null || p.Category.IsActive) &&
                            (p.ProductName.ToLower().Contains(kwLower) ||
                            (p.Category != null && p.Category.CategoryName.ToLower().Contains(kwLower))))
                .OrderByDescending(p => p.StockQuantity > 0)
                .ThenBy(p => p.ProductName)
                .Take(5)
                .ToListAsync();

            if (!matches.Any())
            {
                // Fallback trong bộ nhớ với so khớp đã bỏ dấu: bắt được cả câu gõ
                // không dấu ("mi hao hao") lẫn câu có dấu không khớp nguyên văn.
                var tokens = kwLower.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                    .Where(t => t.Length >= 2)
                                    .Select(t => NormalizeText(t))
                                    .Where(t => t.Length >= 2)
                                    .ToList();
                if (tokens.Count >= 1)
                {
                    var allProducts = await _context.Products
                        .AsNoTracking()
                        .Include(p => p.Category)
                        .Where(p => p.Category == null || p.Category.IsActive)
                        .ToListAsync();
                    matches = allProducts
                        .Where(p => tokens.Any(t => NormalizeText(p.ProductName).Contains(t) ||
                                                    (p.Category != null && NormalizeText(p.Category.CategoryName).Contains(t))))
                        .OrderByDescending(p => tokens.Count(t => NormalizeText(p.ProductName).Contains(t)))
                        .ThenByDescending(p => p.StockQuantity > 0)
                        .Take(5)
                        .ToList();
                }
            }

            if (!matches.Any())
            {
                return new ChatResponse
                {
                    Reply = $"Rất tiếc, mình chưa tìm thấy sản phẩm nào khớp với \"{keyword}\". Bạn thử từ khóa khác hoặc chọn nhu cầu bên dưới nhé!",
                    QuickReplies = DefaultQuickReplies.ToList()
                };
            }

            var promoMap = await _promo.GetActiveSalesAsync();
            var dtos = matches.Select(p => MapToDto(p, promoMap)).ToList();

            return new ChatResponse
            {
                Reply = $"Mình tìm thấy {dtos.Count} sản phẩm phù hợp với \"{keyword}\" (giá & tồn kho cập nhật theo thời gian thực):",
                Products = dtos,
                QuickReplies = new List<string> { "Đang giảm giá gì?", "Có 100k mua gì?", "Món nào rẻ nhất?" }
            };
        }

        // ─── Helpers ─────────────────────────────────────────────────────────────
        private static ChatProductDto MapToDto(Products p, Dictionary<int, ActiveSale> promoMap)
        {
            decimal effective = p.Price;
            int discountPct = 0;

            if (promoMap.TryGetValue(p.ProductID, out var promo) && promo.SalePrice < p.Price && p.Price > 0)
            {
                effective = promo.SalePrice;
                discountPct = (int)Math.Round((p.Price - promo.SalePrice) / p.Price * 100m);
            }

            return new ChatProductDto
            {
                Id = p.ProductID,
                Name = p.ProductName,
                CategoryName = p.Category?.CategoryName ?? "Khác",
                Unit = p.Unit ?? "Gói",
                OriginalPrice = p.Price,
                EffectivePrice = effective,
                DiscountPct = discountPct,
                Stock = p.StockQuantity,
                IsLowStock = p.StockQuantity > 0 && p.StockQuantity <= 20,
                Image = string.IsNullOrWhiteSpace(p.ImageURL) ? "" : p.ImageURL,
                Url = $"/sanpham/chitiet/{p.ProductID}"
            };
        }

        private static string? FindCategoryInMessage(string msg, List<Products> products)
        {
            var categories = products
                .Select(p => p.Category?.CategoryName)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Select(c => c!)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var normMsg = NormalizeText(msg);

            // Ưu tiên danh mục được nhắc sớm nhất trong câu, không phụ thuộc thứ tự DB.
            var exact = categories
                .Where(c => normMsg.Contains(NormalizeText(c)))
                .OrderBy(c => normMsg.IndexOf(NormalizeText(c), StringComparison.Ordinal))
                .FirstOrDefault();
            if (exact != null) return exact;

            // Alias: thử lần lượt, chỉ trả về khi thật sự tìm thấy danh mục khớp.
            var aliases = new[]
            {
                (Terms: new[] { "mì", "mi goi" }, Term: "Mì"),
                (Terms: new[] { "nước ngọt", "giải khát", "nước uống" }, Term: "Nước giải khát"),
                (Terms: new[] { "sữa" }, Term: "Sữa"),
                (Terms: new[] { "bánh", "kẹo" }, Term: "Bánh kẹo"),
                (Terms: new[] { "gia vị", "đồ khô", "dầu ăn", "nước mắm", "gạo" }, Term: "Gia vị"),
                (Terms: new[] { "hóa phẩm", "bột giặt", "nước rửa" }, Term: "Hóa phẩm"),
                (Terms: new[] { "cá nhân", "kem đánh răng", "khăn giấy" }, Term: "cá nhân"),
                (Terms: new[] { "gia dụng" }, Term: "gia dụng"),
                (Terms: new[] { "ăn vặt" }, Term: "Ăn vặt")
            };

            foreach (var alias in aliases)
            {
                if (!ContainsAny(msg, alias.Terms)) continue;
                var found = MatchCategoryName(categories, alias.Term);
                if (found != null) return found;
            }

            return null;
        }

        /// <summary>
        /// Khớp tên danh mục thật trong DB với từ khóa lõi: ưu tiên khớp chính xác
        /// (sau khi bỏ dấu), sau đó khớp "chứa nhau" hai chiều.
        /// </summary>
        private static string? MatchCategoryName(IEnumerable<string> categoryNames, string term)
        {
            var normTerm = NormalizeText(term);
            if (string.IsNullOrWhiteSpace(normTerm)) return null;

            var list = categoryNames.Where(c => !string.IsNullOrWhiteSpace(c)).ToList();

            return list.FirstOrDefault(c => NormalizeText(c) == normTerm)
                ?? list.FirstOrDefault(c => NormalizeText(c).Contains(normTerm))
                ?? list.FirstOrDefault(c => normTerm.Contains(NormalizeText(c)));
        }

        /// <summary>
        /// Trích ngân sách từ câu đã chuẩn hóa (bỏ dấu, lowercase).
        /// Xử lý đúng: 100k, 1.5tr, 1,5 triệu, 50.000đ, 50,000đ, 1.000.000đ, dưới 200000...
        /// Bỏ qua các con số không phải tiền: "mua 2 gói mì", "coca 1.5l", "mì 75g",
        /// "bao nhiêu tiền mì hảo hảo 12k" (hỏi giá 1 món, không phải ngân sách).
        /// </summary>
        private static decimal? ExtractBudget(string msg)
        {
            var text = NormalizeText(msg);
            if (string.IsNullOrWhiteSpace(text)) return null;

            bool explicitBudgetContext = ContainsAny(text,
                "ngân sách", "dưới", "tối đa", "không quá", "tầm", "khoảng",
                "mua gì", "rẻ hơn", "ít hơn", "budget", "giá khoảng")
                || Regex.IsMatch(text, @"^\s*\d");
            // "tiền" đứng một mình khá mơ hồ (kể cả trong "bao nhiêu tiền") nên
            // chỉ tính là ngữ cảnh tiền phụ trợ, không dùng để phá guard hỏi-giá bên dưới.
            bool strongMoneyContext = explicitBudgetContext || ContainsAny(text, "tiền");
            bool priceQuestionContext = ContainsAny(text,
                "bao nhiêu tiền", "giá bao nhiêu", "bao nhiêu", "có bán", "còn bán", "còn hàng");

            var matches = Regex.Matches(text,
                @"(\d{1,3}(?:[.,]\d{3})+(?:[.,]\d+)?|\d+(?:[.,]\d+)?)(\s*(?:k|ngan|nghin|trieu|tr|dong|vnd|d)(?![a-z]))?");

            foreach (Match m in matches)
            {
                var numStr = m.Groups[1].Value;
                var unit = Regex.Replace(m.Groups[2].Value, @"\s+", "").ToLowerInvariant();
                var afterIndex = m.Index + m.Length;

                // Số dính liền chữ lạ (vd "1.5l", "75g", "500ml") -> không phải tiền, bỏ qua
                if (string.IsNullOrEmpty(unit) && afterIndex < text.Length && char.IsLetter(text[afterIndex]))
                    continue;

                // Số đi kèm đơn vị đo lường ("2 gói", "3 chai", "1 lít"...) -> bỏ qua
                var rest = afterIndex < text.Length ? text[afterIndex..].TrimStart() : string.Empty;
                var nextWordMatch = Regex.Match(rest, @"^[a-z]+");
                var nextWord = nextWordMatch.Success ? nextWordMatch.Value : string.Empty;
                if (nextWord is "goi" or "chai" or "lon" or "hop" or "thung" or "bich" or "lit" or "ml"
                    or "kg" or "gam" or "qua" or "cai" or "chiec" or "thanh" or "vien" or "g" or "l")
                    continue;

                bool isScaledUnit = unit is "k" or "ngan" or "nghin" or "ngàn" or "nghìn"
                    or "tr" or "trieu" or "triệu";
                bool isMoneyUnit = isScaledUnit || unit is "dong" or "đồng" or "vnd" or "d" or "đ";

                // Hỏi giá 1 sản phẩm cụ thể ("mì hảo hảo 12k bao nhiêu tiền") không phải ngân sách,
                // trừ khi có ngữ cảnh ngân sách rõ ràng ("dưới 100k", "có 100k mua gì"...).
                if (priceQuestionContext && !explicitBudgetContext)
                    continue;

                bool isGroupedThousands = Regex.IsMatch(numStr, @"^\d{1,3}([.,]\d{3})+$");

                if (isScaledUnit)
                {
                    if (!TryParseNumberToken(numStr, isScaledUnit: true, out var scaled))
                        continue;
                    var factor = unit is "tr" or "trieu" or "triệu" ? 1000000m : 1000m;
                    var scaledVal = scaled * factor;
                    return scaledVal > 0 ? scaledVal : null;
                }

                if (isMoneyUnit)
                {
                    // Đã có đơn vị đ/đồng/vnd nên coi là tiền kể cả khi thiếu từ khóa tiền
                    if (!TryParseNumberToken(numStr, isScaledUnit: false, out var moneyVal))
                        continue;
                    return moneyVal > 0 ? moneyVal : null;
                }

                // Không có đơn vị tiền: chỉ nhận dạng rõ ràng mới tính là ngân sách
                if (!strongMoneyContext)
                    continue;

                if (isGroupedThousands)
                {
                    if (!TryParseNumberToken(numStr, isScaledUnit: false, out var groupedVal))
                        continue;
                    return groupedVal > 0 ? groupedVal : null;
                }

                // Số nguyên trần: >= 1000 lấy nguyên giá trị; < 1000 hiểu là "nghìn"
                // (chỉ khi có ngữ cảnh tiền mạnh, vd "có 100 mua gì"). Số thập phân
                // trần ("1.5") không đủ tin cậy -> bỏ qua, tìm số tiếp theo.
                if (numStr.Contains('.') || numStr.Contains(','))
                    continue;
                if (!long.TryParse(numStr, out var plain))
                    continue;
                var plainVal = plain >= 1000 ? plain : plain * 1000m;
                return plainVal > 0 ? plainVal : null;
            }

            return null;
        }

        /// <summary>
        /// Parse token số theo ngữ cảnh:
        /// - Đơn vị phóng đại (k/tr): dấu phân cách đơn lẻ là thập phân (1.5k, 1,5tr).
        /// - Đơn vị tiền/không đơn vị: nhóm 3 số là phân cách nghìn (50.000đ, 1.000.000).
        /// </summary>
        private static bool TryParseNumberToken(string numStr, bool isScaledUnit, out decimal value)
        {
            value = 0;
            var s = numStr.Trim();
            if (string.IsNullOrEmpty(s)) return false;

            bool hasDot = s.Contains('.');
            bool hasComma = s.Contains(',');

            if (hasDot && hasComma)
            {
                // Dấu phân cách cuối cùng là thập phân, dấu còn lại là nghìn
                int lastDot = s.LastIndexOf('.');
                int lastComma = s.LastIndexOf(',');
                if (lastComma > lastDot)
                    s = s.Replace(".", "").Replace(',', '.');
                else
                    s = s.Replace(",", "");
            }
            else if (hasDot || hasComma)
            {
                char sep = hasDot ? '.' : ',';
                int sepCount = s.Count(c => c == sep);
                var parts = s.Split(sep);
                bool isThousandsGrouping = parts.Length > 1
                    && parts.Skip(1).All(p => p.Length == 3);

                if (sepCount > 1 || (!isScaledUnit && isThousandsGrouping))
                    s = s.Replace(sep.ToString(), "");
                else
                    s = s.Replace(sep, '.');
            }

            return decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out value);
        }

        /// <summary>
        /// Chuẩn hóa để so khớp không dấu: lowercase, đ->d, bỏ dấu tổ hợp
        /// (vd: "Mì Hảo Hảo" -> "mi hao hao", "Có" -> "co").
        /// </summary>
        private static string NormalizeText(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;

            var lowered = text.ToLowerInvariant().Replace('đ', 'd');
            var decomposed = lowered.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(decomposed.Length);
            foreach (var ch in decomposed)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                    sb.Append(ch);
            }
            return sb.ToString().Normalize(NormalizationForm.FormC).Trim();
        }

        private static bool IsGreeting(string msg)
        {
            // msg đã NormalizeText ở Ask; danh sách dưới đây viết dạng không dấu cho khớp
            var greetings = new[] { "xin chao", "chao", "hello", "hi", "hey", "alo", "shop oi", "ban oi" };
            var cleaned = Regex.Replace(NormalizeText(msg), @"[^\p{L}\p{N}\s]", "").Trim();
            return greetings.Any(g => cleaned == g || (cleaned.StartsWith(g + " ") && cleaned.Length <= g.Length + 6));
        }

        private static bool ContainsAny(string text, params string[] terms)
        {
            var normText = NormalizeText(text);
            return terms.Any(t => normText.Contains(NormalizeText(t)));
        }

        private static string ExtractKeyword(string raw, string[]? extraStopWords = null)
        {
            var stopWords = new[]
            {
                "cho mình hỏi", "cho tôi hỏi", "cho em hỏi", "shop ơi", "bạn ơi", "ad ơi",
                "có bán", "còn bán", "còn hàng", "có hàng", "bao nhiêu tiền", "bao nhiêu",
                "giá bao nhiêu", "giá sao", "nhiêu tiền", "giá của", "tìm giúp", "tìm kiếm",
                "muốn mua", "cần mua", "đặt mua", "xem sản phẩm", "sản phẩm", "mặt hàng",
                "không ạ", "không vậy", "không", "nhé", "nha", "ạ", "vậy", "giúp mình",
                "tìm", "mua", "giá", "còn", "có", "bán", "với", "cho", "tôi", "mình", "em"
            };

            // Loại thêm % _ [ ] \ để từ khóa không bị hiểu thành wildcard LIKE của SQL.
            // Chuẩn hóa bỏ dấu cả câu lẫn stopword để gõ có dấu hay không đều trích đúng từ khóa;
            // từ khóa trả về cũng đã bỏ dấu (phía tìm kiếm so khớp lại trên dạng đã bỏ dấu).
            var text = " " + Regex.Replace(NormalizeText(raw), @"[?!.,:;()%_\\\[\]""']", " ") + " ";
            foreach (var sw in stopWords.Concat(extraStopWords ?? Array.Empty<string>()))
            {
                text = text.Replace(" " + NormalizeText(sw) + " ", " ");
            }

            return Regex.Replace(text, @"\s+", " ").Trim();
        }
    }
}
