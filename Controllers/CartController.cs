using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAn.Models;
using DoAn.Models.ViewModels;
using DoAn.Services;

namespace DoAn.Controllers
{
    public class CartController : Controller
    {
        private readonly DataContext _context;
        private readonly PromotionService _promo;
        private readonly VnPayService _vnPay;

        public CartController(DataContext context, PromotionService promo, VnPayService vnPay)
        {
            _context = context;
            _promo = promo;
            _vnPay = vnPay;
        }

        // GET: /giohang
        [Route("giohang")]
        public IActionResult Index()
        {
            return View();
        }

        // GET: /thanhtoan
        [Route("thanhtoan")]
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var model = new CheckoutViewModel();

            // Nếu người dùng đã đăng nhập, tự động điền sẵn thông tin họ tên, SĐT và Sổ địa chỉ
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (int.TryParse(userIdStr, out int userId))
                {
                    var user = await _context.Users.FindAsync(userId);
                    if (user != null)
                    {
                        model.ReceiverName = user.FullName ?? "";
                        model.ReceiverPhone = user.Phone ?? "";
                    }

                    // Tải danh sách Sổ địa chỉ của người dùng từ CSDL
                    var addresses = await _context.UserAddresses
                        .Where(a => a.UserID == userId)
                        .OrderByDescending(a => a.IsDefault)
                        .ThenByDescending(a => a.AddressID)
                        .ToListAsync();

                    ViewBag.SavedAddresses = addresses;

                    // Tự động điền địa chỉ mặc định
                    var defaultAddr = addresses.FirstOrDefault(a => a.IsDefault) ?? addresses.FirstOrDefault();
                    if (defaultAddr != null)
                    {
                        model.ReceiverName = defaultAddr.ReceiverName;
                        model.ReceiverPhone = defaultAddr.ReceiverPhone;
                        model.AddressDetail = defaultAddr.AddressDetail;
                    }
                }
            }

            return View(model);
        }

        // POST: /Cart/ProcessCheckout
        [HttpPost]
        public async Task<IActionResult> ProcessCheckout([FromBody] CheckoutViewModel model)
        {
            if (model == null || model.Items == null || !model.Items.Any())
            {
                return Json(new { success = false, message = "Giỏ hàng của bạn đang trống! Vui lòng chọn sản phẩm trước khi đặt hàng." });
            }

            if (string.IsNullOrWhiteSpace(model.ReceiverName))
            {
                return Json(new { success = false, message = "Vui lòng nhập họ và tên người nhận hàng." });
            }

            if (string.IsNullOrWhiteSpace(model.ReceiverPhone))
            {
                return Json(new { success = false, message = "Vui lòng nhập số điện thoại người nhận." });
            }

            if (string.IsNullOrWhiteSpace(model.AddressDetail))
            {
                return Json(new { success = false, message = "Vui lòng nhập địa chỉ nhận hàng chi tiết." });
            }

            // Xác định UserID liên kết với đơn hàng
            int orderUserId = 4; // Mặc định khách hàng Lê Hoàng Nam
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (int.TryParse(userIdStr, out int uid))
                {
                    orderUserId = uid;
                }
            }
            else
            {
                // Thử tìm user có số điện thoại này
                var matchedUser = await _context.Users.FirstOrDefaultAsync(u => u.Phone == model.ReceiverPhone.Trim());
                if (matchedUser != null)
                {
                    orderUserId = matchedUser.UserID;
                }
            }

            // Tính toán tạm tính và phí vận chuyển
            decimal subtotal = 0;
            var orderItems = new List<OrderItem>();

            foreach (var item in model.Items)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                decimal unitPrice = product != null ? await _promo.GetEffectivePriceAsync(product) : item.Price;
                string pName = product != null ? product.ProductName : item.ProductName;
                int qty = item.Quantity > 0 ? item.Quantity : 1;
                decimal lineTotal = unitPrice * qty;

                subtotal += lineTotal;

                // Trừ số lượng tồn kho của sản phẩm khi khách đặt mua
                if (product != null)
                {
                    product.StockQuantity = Math.Max(0, product.StockQuantity - qty);
                    _context.Products.Update(product);
                }

                orderItems.Add(new OrderItem
                {
                    ProductID = item.ProductId,
                    ProductName = pName,
                    UnitPrice = unitPrice,
                    Quantity = qty,
                    LineTotal = lineTotal
                });
            }

            // Phí vận chuyển tiêu chuẩn: 15.000₫ (hoặc miễn phí nếu từ 200.000₫)
            decimal standardShippingFee = subtotal >= 200000 ? 0 : 15000;
            decimal shippingDiscount = model.ShippingDiscount;
            decimal shippingFee = Math.Max(0, standardShippingFee - shippingDiscount);

            decimal productDiscount = model.ProductDiscount > 0 ? model.ProductDiscount : (model.DiscountAmount > 0 && shippingDiscount == 0 ? model.DiscountAmount : 0);
            decimal totalDiscount = productDiscount + (standardShippingFee - shippingFee);
            decimal totalAmount = Math.Max(0, subtotal + shippingFee - productDiscount);

            // Ghi chú đơn hàng kèm chi tiết 2 loại Voucher
            string? note = model.Note?.Trim();
            var voucherNotes = new List<string>();

            if (!string.IsNullOrEmpty(model.ProductVoucherCode))
            {
                voucherNotes.Add($"[Voucher SP: {model.ProductVoucherCode.ToUpper()} (-{productDiscount:N0}₫)]");
            }
            if (!string.IsNullOrEmpty(model.ShippingVoucherCode))
            {
                voucherNotes.Add($"[Voucher Ship: {model.ShippingVoucherCode.ToUpper()} (-{shippingDiscount:N0}₫)]");
            }
            if (voucherNotes.Count == 0 && !string.IsNullOrEmpty(model.VoucherCode))
            {
                voucherNotes.Add($"[Voucher: {model.VoucherCode.ToUpper()} (-{totalDiscount:N0}₫)]");
            }

            if (voucherNotes.Count > 0)
            {
                var vJoined = string.Join(" ", voucherNotes);
                note = string.IsNullOrEmpty(note) ? vJoined : $"{note} | {vJoined}";
            }

            // Trừ số lượng voucher đã dùng trong kho tài khoản SQL của người dùng
            if (orderUserId > 0)
            {
                var codesToDeduct = new List<string>();
                if (!string.IsNullOrWhiteSpace(model.ProductVoucherCode)) codesToDeduct.Add(model.ProductVoucherCode.Trim().ToUpper());
                if (!string.IsNullOrWhiteSpace(model.ShippingVoucherCode)) codesToDeduct.Add(model.ShippingVoucherCode.Trim().ToUpper());
                if (codesToDeduct.Count == 0 && !string.IsNullOrWhiteSpace(model.VoucherCode)) codesToDeduct.Add(model.VoucherCode.Trim().ToUpper());

                foreach (var c in codesToDeduct.Distinct())
                {
                    var vDb = await _context.Vouchers.FirstOrDefaultAsync(x => x.Code == c);
                    if (vDb != null)
                    {
                        var uv = await _context.UserVouchers.FirstOrDefaultAsync(x => x.UserID == orderUserId && x.VoucherID == vDb.VoucherID && x.Quantity > 0);
                        if (uv != null)
                        {
                            uv.Quantity -= 1;
                        }
                        vDb.RemainingQuantity = Math.Max(0, vDb.RemainingQuantity - 1);
                    }
                }
            }

            // Tạo mã đơn hàng: DH + ngày tháng + 6 số ngẫu nhiên mật mã học,
            // kiểm tra trùng với các đơn đã có (tránh dò/trùng mã đơn).
            string orderCode;
            int attempts = 0;
            do
            {
                orderCode = $"DH{DateTime.Now:yyMMdd}{RandomNumberGenerator.GetInt32(100000, 999999)}";
                attempts++;
            } while (attempts < 10 && await _context.Orders.AnyAsync(o => o.OrderCode == orderCode));

            bool isVnPay = (model.PaymentMethod ?? "").Contains("VNPay", StringComparison.OrdinalIgnoreCase);

            var order = new Order
            {
                OrderCode = orderCode,
                UserID = orderUserId,
                OrderDate = DateTime.Now,
                ReceiverName = model.ReceiverName.Trim(),
                ReceiverPhone = model.ReceiverPhone.Trim(),
                AddressDetail = model.AddressDetail.Trim(),
                PaymentMethod = model.PaymentMethod ?? "COD - Thanh toán khi nhận hàng",
                Subtotal = subtotal,
                ShippingFee = shippingFee,
                TotalAmount = totalAmount,
                Note = note,
                Status = isVnPay ? "Chờ thanh toán" : "Đang xử lý",
                OrderItems = orderItems
            };

            _context.Orders.Add(order);
            // Xóa các món đã mua khỏi giỏ hàng lưu trong CSDL (nếu đã đăng nhập)
            if (User.Identity?.IsAuthenticated == true && orderUserId > 0)
            {
                var dbCart = await _context.Carts
                    .Include(c => c.CartItems)
                    .FirstOrDefaultAsync(c => c.UserID == orderUserId);
                if (dbCart != null)
                {
                    var purchasedIds = orderItems.Select(oi => oi.ProductID).ToHashSet();
                    var toRemove = dbCart.CartItems.Where(ci => purchasedIds.Contains(ci.ProductID)).ToList();
                    if (toRemove.Any())
                    {
                        _context.CartItems.RemoveRange(toRemove);
                        dbCart.UpdatedAt = DateTime.Now;
                    }
                }
            }

            await _context.SaveChangesAsync();

            // 1. Gửi thông báo cho Admin (Đơn mới)
            _context.Notifications.Add(new Notification
            {
                UserID = null,
                TargetRole = "Admin",
                Title = $"Đơn hàng mới #{order.OrderCode}",
                Message = $"Khách hàng {order.ReceiverName} vừa đặt đơn hàng #{order.OrderCode} ({order.TotalAmount:N0}₫)",
                Link = $"/Admin/Orders/Details/{order.OrderID}",
                Type = "NewOrder",
                IsRead = false,
                CreatedAt = DateTime.Now
            });

            // 2. Gửi thông báo cho Khách hàng
            if (orderUserId > 0)
            {
                _context.Notifications.Add(new Notification
                {
                    UserID = orderUserId,
                    TargetRole = "Customer",
                    Title = $"Đã đặt hàng & đang chuẩn bị (#{order.OrderCode})",
                    Message = $"Đơn hàng #{order.OrderCode} đã được đặt thành công ({order.TotalAmount:N0}₫). Cửa hàng đang chuẩn bị và đóng gói sản phẩm.",
                    Link = "/Account/Profile?tab=orders",
                    Type = "NewOrder",
                    IsRead = false,
                    CreatedAt = DateTime.Now
                });
            }
            await _context.SaveChangesAsync();

            string redirectUrl = $"/Cart/Success?id={order.OrderID}";
            if (isVnPay)
            {
                string returnUrl = $"{Request.Scheme}://{Request.Host}/Cart/VnPayReturn";
                redirectUrl = _vnPay.CreatePaymentUrl(HttpContext, order, returnUrl);
            }

            return Json(new
            {
                success = true,
                orderId = order.OrderID,
                orderCode = order.OrderCode,
                totalAmount = order.TotalAmount,
                redirectUrl = redirectUrl
            });
        }

        // GET: /Cart/VnPayReturn
        [HttpGet]
        public async Task<IActionResult> VnPayReturn()
        {
            if (!_vnPay.ValidateSignature(Request.Query))
            {
                TempData["Error"] = "Chữ ký giao dịch VNPay không hợp lệ.";
                return RedirectToAction("Index", "Home");
            }

            var orderCode = Request.Query["vnp_TxnRef"].ToString();
            var responseCode = Request.Query["vnp_ResponseCode"].ToString();
            var transStatus = Request.Query["vnp_TransactionStatus"].ToString();
            var transNo = Request.Query["vnp_TransactionNo"].ToString();

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.OrderCode == orderCode);

            if (order == null)
            {
                return RedirectToAction("Index", "Home");
            }

            if (responseCode == "00" && transStatus == "00")
            {
                if (order.Status == "Chờ thanh toán")
                {
                    order.Status = "Đang xử lý";
                    var payNote = $"[Đã thanh toán VNPay - Mã GD: {transNo}]";
                    order.Note = string.IsNullOrWhiteSpace(order.Note) ? payNote : $"{order.Note} | {payNote}";
                    await _context.SaveChangesAsync();
                }
                return Redirect($"/Cart/Success?id={order.OrderID}&vnpay=success");
            }
            else
            {
                if (order.Status == "Chờ thanh toán")
                {
                    // Hoàn lại tồn kho nếu giao dịch VNPay thất bại / khách hủy
                    var productIds = order.OrderItems.Select(oi => oi.ProductID).Distinct().ToList();
                    var products = await _context.Products.Where(p => productIds.Contains(p.ProductID)).ToDictionaryAsync(p => p.ProductID);
                    foreach (var item in order.OrderItems)
                    {
                        if (products.TryGetValue(item.ProductID, out var prod))
                        {
                            prod.StockQuantity += item.Quantity;
                        }
                    }

                    order.Status = "Đã hủy";
                    var failNote = $"[Thanh toán VNPay thất bại / Đã hủy - Mã: {responseCode}]";
                    order.Note = string.IsNullOrWhiteSpace(order.Note) ? failNote : $"{order.Note} | {failNote}";
                    await _context.SaveChangesAsync();
                }
                return Redirect($"/Cart/Success?id={order.OrderID}&vnpay=failed");
            }
        }

        // GET: /Cart/Success
        [HttpGet]
        public async Task<IActionResult> Success(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.OrderID == id);

            if (order == null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(order);
        }

        // POST: /Cart/CancelOrder (Khách hàng hủy đơn khi đang soạn đồ/đang xử lý)
        [HttpPost]
        public async Task<IActionResult> CancelOrder([FromBody] CancelOrderRequest request)
        {
            if (request == null || request.OrderId <= 0)
            {
                return Json(new { success = false, message = "Mã đơn hàng không hợp lệ." });
            }

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.OrderID == request.OrderId);

            if (order == null)
            {
                return Json(new { success = false, message = "Không tìm thấy thông tin đơn hàng." });
            }

            // Theo quy định: Nếu đơn đang xử lý thì khách được hủy
            if (order.Status != "Đang xử lý")
            {
                return Json(new { success = false, message = $"Chỉ có thể hủy đơn khi cửa hàng đang chuẩn bị (Đang xử lý). Đơn của bạn hiện đang '{order.Status}'." });
            }

            order.Status = "Đã hủy";

            // Hoàn lại số lượng tồn kho
            foreach (var item in order.OrderItems)
            {
                var prod = await _context.Products.FindAsync(item.ProductID);
                if (prod != null)
                {
                    prod.StockQuantity += item.Quantity;
                }
            }

            // Gửi thông báo cho Admin
            _context.Notifications.Add(new Notification
            {
                UserID = null,
                TargetRole = "Admin",
                Title = $"Đơn hàng đã hủy #{order.OrderCode}",
                Message = $"Khách hàng {order.ReceiverName} đã hủy đơn hàng #{order.OrderCode}.",
                Link = $"/Admin/Orders/Details/{order.OrderID}",
                Type = "Cancelled",
                IsRead = false,
                CreatedAt = DateTime.Now
            });

            // Gửi thông báo cho Khách hàng
            if (order.UserID > 0)
            {
                _context.Notifications.Add(new Notification
                {
                    UserID = order.UserID,
                    TargetRole = "Customer",
                    Title = $"Đơn hàng đã hủy (#{order.OrderCode})",
                    Message = $"Đơn hàng #{order.OrderCode} đã được hủy thành công theo yêu cầu của bạn.",
                    Link = "/Account/Profile?tab=orders",
                    Type = "Cancelled",
                    IsRead = false,
                    CreatedAt = DateTime.Now
                });
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = $"Đã hủy đơn hàng #{order.OrderCode} thành công. Tồn kho sản phẩm đã được hoàn trả." });
        }

        // POST: /Cart/ConfirmReceived (Khách hàng xác nhận đã nhận được hàng)
        [HttpPost]
        public async Task<IActionResult> ConfirmReceived([FromBody] ConfirmReceivedRequest request)
        {
            if (request == null || request.OrderId <= 0)
            {
                return Json(new { success = false, message = "Mã đơn hàng không hợp lệ." });
            }

            var order = await _context.Orders.FindAsync(request.OrderId);
            if (order == null)
            {
                return Json(new { success = false, message = "Không tìm thấy thông tin đơn hàng." });
            }

            if (order.Status != "Đang giao hàng")
            {
                return Json(new { success = false, message = $"Đơn hàng hiện tại đang ở trạng thái '{order.Status}'." });
            }

            order.Status = "Hoàn thành";

            // 1. Gửi thông báo cho Admin
            _context.Notifications.Add(new Notification
            {
                UserID = null,
                TargetRole = "Admin",
                Title = $"Khách nhận hàng #{order.OrderCode}",
                Message = $"Khách hàng {order.ReceiverName} đã xác nhận nhận hàng thành công đơn #{order.OrderCode}.",
                Link = $"/Admin/Orders/Details/{order.OrderID}",
                Type = "Received",
                IsRead = false,
                CreatedAt = DateTime.Now
            });

            // 2. Gửi thông báo cho Khách hàng
            if (order.UserID > 0)
            {
                _context.Notifications.Add(new Notification
                {
                    UserID = order.UserID,
                    TargetRole = "Customer",
                    Title = $"Đã nhận hàng thành công (#{order.OrderCode})",
                    Message = $"Bạn đã nhận được hàng thành công. Hãy bấm Đánh giá sản phẩm để chia sẻ cảm nhận nhé!",
                    Link = "/Account/Profile?tab=orders",
                    Type = "Received",
                    IsRead = false,
                    CreatedAt = DateTime.Now
                });
            }

            await _context.SaveChangesAsync();

            return Json(new { success = true, message = $"Cảm ơn bạn! Đơn hàng #{order.OrderCode} đã được xác nhận hoàn thành. Bạn có thể viết đánh giá sản phẩm ngay bây giờ." });
        }
    }

    public class CancelOrderRequest
    {
        public int OrderId { get; set; }
    }

    public class ConfirmReceivedRequest
    {
        public int OrderId { get; set; }
    }
}
