using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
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

        public ChatbotController(DataContext context, PromotionService promo)
        {
            _context = context;
            _promo = promo;
        }

        public class ChatRequest
        {
            public string Message { get; set; } = string.Empty;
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
        }

        private static readonly string[] DefaultQuickReplies =
        {
            "Có 100k mua gì?",
            "Gợi ý thực đơn",
            "Đang giảm giá gì?",
            "Món nào rẻ nhất?",
            "Hàng sắp hết"
        };

        [HttpPost("ask")]
        public async Task<IActionResult> Ask([FromBody] ChatRequest request)
        {
            var raw = (request?.Message ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(raw))
            {
                return Ok(new ChatResponse
                {
                    Reply = "Bạn cần mình tìm sản phẩm, gợi ý theo ngân sách hay kiểm tra tình trạng hàng hóa gì ạ?",
                    QuickReplies = DefaultQuickReplies.ToList()
                });
            }

            var msg = raw.ToLowerInvariant();

            // 1. Chào hỏi
            if (IsGreeting(msg))
            {
                return Ok(new ChatResponse
                {
                    Reply = "Xin chào bạn! Mình là trợ lý mua sắm 24/7 của Tạp Hóa Nhà Mình. Mình có thể giúp bạn:\n• Tìm sản phẩm, kiểm tra giá & tồn kho thực tế\n• Mua sắm theo ngân sách & gợi ý tiết kiệm\n• Gợi ý thực đơn & lọc theo nhu cầu\n• So sánh món rẻ nhất / đắt nhất theo loại\n• Nhắc sản phẩm sắp hết hàng & tra cứu đơn",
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

            // 5. Tiết kiệm tiền
            if (ContainsAny(msg, "tiết kiệm", "săn sale", "mua sao cho rẻ", "giá hời", "ưu đãi nhất"))
            {
                return Ok(await HandleSaveMoneyQueryAsync());
            }

            // 6. Khuyến mãi / Flash Sale
            if (ContainsAny(msg, "khuyến mãi", "giảm giá", "flash sale", "đang sale", "sale"))
            {
                return Ok(await HandlePromotionQueryAsync());
            }

            // 7. Gợi ý thực đơn
            if (ContainsAny(msg, "thực đơn", "hôm nay ăn gì", "ăn gì", "nấu gì", "bữa sáng", "bữa trưa", "bữa tối", "nấu cơm", "nấu ăn tối"))
            {
                return Ok(await HandleMenuSuggestionAsync(msg));
            }

            // 8. Mua sắm theo ngân sách (có số tiền: 100k, 50.000đ, dưới 30k...)
            var budget = ExtractBudget(msg);
            if (budget.HasValue && (ContainsAny(msg, "ngân sách", "có", "tầm", "khoảng", "dưới", "tối đa", "không quá", "tiền", "mua gì", "rẻ hơn", "ít hơn") || Regex.IsMatch(msg, @"^\s*\d")))
            {
                bool isMaxFilter = ContainsAny(msg, "dưới", "tối đa", "không quá", "rẻ hơn", "ít hơn");
                return Ok(await HandleBudgetQueryAsync(budget.Value, isMaxFilter, msg));
            }

            // 9. Biết cái nào rẻ, đắt theo sản phẩm / dòng / danh mục
            if (ContainsAny(msg, "rẻ nhất", "giá thấp nhất", "đắt nhất", "mắc nhất", "giá cao nhất", "cái nào rẻ", "cái nào đắt", "loại nào rẻ", "loại nào đắt", "so sánh giá"))
            {
                return Ok(await HandlePriceRankQueryAsync(msg));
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
                    Reply = "Chính sách giao hàng tại Tạp Hóa Nhà Mình:\n• Miễn phí vận chuyển cho đơn từ 200.000₫ trong bán kính 3km.\n• Giao nhanh trong ngày (khung giờ 6:30 – 21:30).\n• Hỗ trợ thanh toán tiền mặt (COD) hoặc chuyển khoản.",
                    QuickReplies = DefaultQuickReplies.ToList()
                });
            }

            if (ContainsAny(msg, "giờ mở cửa", "mấy giờ", "liên hệ", "hotline", "địa chỉ", "đổi trả", "thanh toán", "hỗ trợ"))
            {
                return Ok(new ChatResponse
                {
                    Reply = "Hỗ trợ khách hàng 24/7 — Tạp Hóa Nhà Mình:\n• Giờ giao hàng: 6:30 – 21:30 mỗi ngày (đặt hàng online 24/7).\n• Thanh toán: Tiền mặt (COD) hoặc chuyển khoản.\n• Đổi trả miễn phí trong 24h nếu hàng lỗi hoặc giao nhầm.",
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
            var lowStock = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.StockQuantity > 0 && p.StockQuantity <= 20)
                .OrderBy(p => p.StockQuantity)
                .Take(6)
                .ToListAsync();

            if (!lowStock.Any())
            {
                var lowest = await _context.Products
                    .Include(p => p.Category)
                    .Where(p => p.StockQuantity > 0)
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
                Reply = $"⚠️ Hiện có {lowStock.Count} sản phẩm sắp hết hàng (tồn ≤ 20), bạn nên đặt sớm kẻo hết nhé:",
                Products = lowStock.Select(p => MapToDto(p, promoMap)).ToList(),
                QuickReplies = new List<string> { "Đang giảm giá gì?", "Có 100k mua gì?" }
            };
        }

        // ─── 2. Mua sắm theo ngân sách ───────────────────────────────────────────
        private async Task<ChatResponse> HandleBudgetQueryAsync(decimal budget, bool isMaxFilter, string msg)
        {
            var promoMap = await _promo.GetActiveSalesAsync();
            var allProducts = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.StockQuantity > 0)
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

            var activeVouchers = await _context.Vouchers
                .Where(v => v.IsActive
                            && (!v.StartDate.HasValue || v.StartDate <= now)
                            && (!v.EndDate.HasValue || v.EndDate >= now)
                            && v.RemainingQuantity > 0)
                .OrderByDescending(v => v.DiscountValue)
                .Take(3)
                .ToListAsync();

            var allInStock = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.StockQuantity > 0)
                .ToListAsync();

            var bestDeals = allInStock
                .Select(p => MapToDto(p, promoMap))
                .OrderByDescending(d => d.DiscountPct)
                .ThenBy(d => d.EffectivePrice)
                .Take(5)
                .ToList();

            var voucherText = activeVouchers.Any()
                ? "\n\n🎟️ Mã giảm giá nên dùng khi thanh toán:\n" + string.Join("\n", activeVouchers.Select(v =>
                    $"• [{v.Code}] giảm {(v.DiscountType == "PERCENT" ? $"{v.DiscountValue:0}%" : $"{v.DiscountValue:N0}₫")}" +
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
        private async Task<ChatResponse> HandleMenuSuggestionAsync(string msg)
        {
            var promoMap = await _promo.GetActiveSalesAsync();
            var products = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.StockQuantity > 0)
                .ToListAsync();

            string menuTitle;
            string[] targetCategories;

            if (ContainsAny(msg, "sáng", "nhanh"))
            {
                menuTitle = "Thực đơn Bữa Sáng nhanh gọn (Mì + Sữa/Nước)";
                targetCategories = new[] { "Mì gói", "Sữa & đồ uống", "Bánh kẹo" };
            }
            else if (ContainsAny(msg, "vặt", "xem phim", "liên hoan", "chiều"))
            {
                menuTitle = "Thực đơn Ăn Vặt / Tụ tập bạn bè";
                targetCategories = new[] { "Ăn vặt", "Bánh kẹo", "Nước giải khát" };
            }
            else
            {
                menuTitle = "Gợi ý Thực đơn Bữa Cơm / Nấu ăn tại nhà";
                targetCategories = new[] { "Gia vị & đồ khô", "Mì gói", "Nước giải khát" };
            }

            var picked = new List<ChatProductDto>();
            foreach (var cat in targetCategories)
            {
                var catItems = products
                    .Where(p => p.Category != null && p.Category.CategoryName.Equals(cat, StringComparison.OrdinalIgnoreCase))
                    .Select(p => MapToDto(p, promoMap))
                    .OrderByDescending(d => d.DiscountPct > 0)
                    .ThenBy(d => d.EffectivePrice)
                    .Take(2)
                    .ToList();
                picked.AddRange(catItems);
            }

            if (!picked.Any())
            {
                picked = products.Select(p => MapToDto(p, promoMap)).Take(5).ToList();
            }

            decimal total = picked.Sum(x => x.EffectivePrice);
            return new ChatResponse
            {
                Reply = $"🍽️ {menuTitle}:\nTổng chi phí ước tính cho combo gợi ý: {total:N0}₫.\nBạn có thể tùy chọn thêm bớt món ngay bên dưới:",
                Products = picked.Take(6).ToList(),
                QuickReplies = new List<string> { "Thực đơn bữa sáng", "Thực đơn ăn vặt", "Có 100k mua gì?" }
            };
        }

        // ─── 5. Rẻ nhất / Đắt nhất theo sản phẩm, dòng, danh mục ─────────────────
        private async Task<ChatResponse> HandlePriceRankQueryAsync(string msg)
        {
            var promoMap = await _promo.GetActiveSalesAsync();
            var products = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.StockQuantity > 0)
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
                    var matchedByKw = products.Where(p => p.ProductName.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();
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
            string? targetCategory = null;
            string? needLabel = null;

            if (ContainsAny(msg, "giặt", "rửa chén", "lau nhà", "vệ sinh nhà", "tẩy rửa", "hóa phẩm"))
            {
                targetCategory = "Hóa phẩm gia đình";
                needLabel = "vệ sinh & giặt giũ gia đình";
            }
            else if (ContainsAny(msg, "tắm", "gội", "đánh răng", "cá nhân", "khăn giấy", "vệ sinh cá nhân"))
            {
                targetCategory = "Đồ dùng cá nhân";
                needLabel = "chăm sóc cá nhân";
            }
            else if (ContainsAny(msg, "nấu ăn", "gia vị", "làm bếp", "nêm", "đồ khô"))
            {
                targetCategory = "Gia vị & đồ khô";
                needLabel = "nấu ăn & gia vị";
            }
            else if (ContainsAny(msg, "giải khát", "khát nước", "đồ uống", "nước uống"))
            {
                targetCategory = "Nước giải khát";
                needLabel = "giải khát";
            }
            else if (ContainsAny(msg, "ăn vặt", "nhâm nhi", "buồn miệng"))
            {
                targetCategory = "Ăn vặt";
                needLabel = "ăn vặt";
            }
            else if (ContainsAny(msg, "đồ gia dụng", "gia dụng", "dụng cụ nhà"))
            {
                targetCategory = "Đồ gia dụng";
                needLabel = "đồ gia dụng";
            }

            if (targetCategory == null) return null;

            var promoMap = await _promo.GetActiveSalesAsync();
            var list = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.StockQuantity > 0 && p.Category != null && p.Category.CategoryName == targetCategory)
                .OrderByDescending(p => p.StockQuantity > 0)
                .Take(6)
                .ToListAsync();

            if (!list.Any()) return null;

            return new ChatResponse
            {
                Reply = $"Sản phẩm phù hợp nhu cầu {needLabel} (nhóm {targetCategory}):",
                Products = list.Select(p => MapToDto(p, promoMap)).ToList(),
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
                    .FirstOrDefaultAsync(o => o.OrderCode.ToLower() == orderCode.ToLower());

                if (order == null)
                {
                    return new ChatResponse
                    {
                        Reply = $"Mình không tìm thấy đơn hàng có mã #{orderCode.ToUpper()}. Bạn kiểm tra lại mã đơn giúp mình nhé!",
                        QuickReplies = DefaultQuickReplies.ToList()
                    };
                }

                if (currentUserId == 0 || (order.UserID != currentUserId && !User.IsInRole("Admin") && !User.IsInRole("Staff")))
                {
                    return new ChatResponse
                    {
                        Reply = $"Đơn #{order.OrderCode} hiện đang ở trạng thái: {order.Status}. Vui lòng đăng nhập đúng tài khoản đặt hàng để xem chi tiết đầy đủ.",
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
                    Reply = "Bạn vui lòng đăng nhập tài khoản để mình kiểm tra đơn hàng, hoặc nhắn kèm mã đơn (ví dụ: DH261128471) nhé!",
                    QuickReplies = DefaultQuickReplies.ToList()
                };
            }

            var recentOrders = await _context.Orders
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
                var hsd = v.EndDate.HasValue ? $" — HSD {v.EndDate.Value:dd/MM/yyyy}" : "";
                return $"• Mã [{v.Code}]: {discText}{minOrder}{hsd}";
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
                .Include(p => p.Category)
                .Where(p => promoIds.Contains(p.ProductID) && p.StockQuantity > 0)
                .Take(5)
                .ToListAsync();

            return new ChatResponse
            {
                Reply = $"🔥 Hiện cửa hàng đang có {promoMap.Count} sản phẩm khuyến mãi giá tốt:",
                Products = products.Select(p => MapToDto(p, promoMap)).ToList(),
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
                .Include(p => p.Category)
                .Where(p => p.ProductName.ToLower().Contains(kwLower) ||
                            (p.Category != null && p.Category.CategoryName.ToLower().Contains(kwLower)))
                .OrderByDescending(p => p.StockQuantity > 0)
                .ThenBy(p => p.ProductName)
                .Take(5)
                .ToListAsync();

            if (!matches.Any())
            {
                var tokens = kwLower.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                    .Where(t => t.Length >= 2)
                                    .ToList();
                if (tokens.Count > 1)
                {
                    var allProducts = await _context.Products.Include(p => p.Category).ToListAsync();
                    matches = allProducts
                        .Where(p => tokens.Any(t => p.ProductName.ToLowerInvariant().Contains(t) ||
                                                    (p.Category != null && p.Category.CategoryName.ToLowerInvariant().Contains(t))))
                        .OrderByDescending(p => tokens.Count(t => p.ProductName.ToLowerInvariant().Contains(t)))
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
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var cat in categories)
            {
                if (msg.Contains(cat!, StringComparison.OrdinalIgnoreCase))
                    return cat;
            }

            if (ContainsAny(msg, "mì", "mi goi")) return categories.FirstOrDefault(c => c!.Contains("Mì", StringComparison.OrdinalIgnoreCase));
            if (ContainsAny(msg, "nước ngọt", "giải khát", "nước uống")) return categories.FirstOrDefault(c => c!.Contains("Nước giải khát", StringComparison.OrdinalIgnoreCase));
            if (ContainsAny(msg, "sữa")) return categories.FirstOrDefault(c => c!.Contains("Sữa", StringComparison.OrdinalIgnoreCase));
            if (ContainsAny(msg, "bánh", "kẹo")) return categories.FirstOrDefault(c => c!.Contains("Bánh kẹo", StringComparison.OrdinalIgnoreCase));
            if (ContainsAny(msg, "gia vị", "đồ khô", "dầu ăn", "nước mắm", "gạo")) return categories.FirstOrDefault(c => c!.Contains("Gia vị", StringComparison.OrdinalIgnoreCase));
            if (ContainsAny(msg, "hóa phẩm", "bột giặt", "nước rửa")) return categories.FirstOrDefault(c => c!.Contains("Hóa phẩm", StringComparison.OrdinalIgnoreCase));
            if (ContainsAny(msg, "cá nhân", "kem đánh răng", "khăn giấy")) return categories.FirstOrDefault(c => c!.Contains("cá nhân", StringComparison.OrdinalIgnoreCase));
            if (ContainsAny(msg, "gia dụng")) return categories.FirstOrDefault(c => c!.Contains("gia dụng", StringComparison.OrdinalIgnoreCase));
            if (ContainsAny(msg, "ăn vặt")) return categories.FirstOrDefault(c => c!.Contains("Ăn vặt", StringComparison.OrdinalIgnoreCase));

            return null;
        }

        private static decimal? ExtractBudget(string msg)
        {
            var m = Regex.Match(msg, @"(\d+(?:[.,]\d+)?)\s*(k|ngàn|nghìn|tr|triệu|đ|đồng|vnd)?\b", RegexOptions.IgnoreCase);
            if (!m.Success) return null;

            var numStr = m.Groups[1].Value;
            var unit = m.Groups[2].Value.ToLowerInvariant();

            if (string.IsNullOrEmpty(unit) && numStr.Contains('.'))
                numStr = numStr.Replace(".", "");
            else
                numStr = numStr.Replace(",", ".");

            if (!decimal.TryParse(numStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal val))
                return null;

            if (unit is "k" or "ngàn" or "nghìn") val *= 1000m;
            else if (unit is "tr" or "triệu") val *= 1000000m;
            else if (string.IsNullOrEmpty(unit) && val < 1000) val *= 1000m;

            return val > 0 ? val : null;
        }

        private static bool IsGreeting(string msg)
        {
            var greetings = new[] { "xin chào", "chào", "hello", "hi", "hey", "alo", "shop ơi", "bạn ơi" };
            var cleaned = Regex.Replace(msg, @"[^\p{L}\p{N}\s]", "").Trim();
            return greetings.Any(g => cleaned == g || (cleaned.StartsWith(g + " ") && cleaned.Length <= g.Length + 6));
        }

        private static bool ContainsAny(string text, params string[] terms)
            => terms.Any(t => text.Contains(t, StringComparison.OrdinalIgnoreCase));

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

            var text = " " + Regex.Replace(raw.ToLowerInvariant(), @"[?!.,:;()""']", " ") + " ";
            foreach (var sw in stopWords.Concat(extraStopWords ?? Array.Empty<string>()))
            {
                text = text.Replace(" " + sw + " ", " ");
            }

            return Regex.Replace(text, @"\s+", " ").Trim();
        }
    }
}
