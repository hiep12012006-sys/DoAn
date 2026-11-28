using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAn.Models;

namespace DoAn.Controllers
{
    public class VoucherController : Controller
    {
        private readonly DataContext _context;

        public VoucherController(DataContext context)
        {
            _context = context;
        }

        // GET: /Voucher
        public async Task<IActionResult> Index()
        {
            var now = DateTime.Now;
            var vouchers = await _context.Vouchers
                .Where(v => v.IsActive && (v.EndDate == null || v.EndDate >= now))
                .OrderByDescending(v => v.VoucherID)
                .ToListAsync();

            var userVoucherCounts = new Dictionary<int, int>();
            bool isAuthenticated = User.Identity != null && User.Identity.IsAuthenticated;

            if (isAuthenticated)
            {
                var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (int.TryParse(userIdStr, out int userId))
                {
                    var userVouchers = await _context.UserVouchers
                        .Where(uv => uv.UserID == userId && uv.Quantity > 0)
                        .ToListAsync();

                    userVoucherCounts = userVouchers.ToDictionary(uv => uv.VoucherID, uv => uv.Quantity);
                }
            }

            ViewBag.UserVoucherCounts = userVoucherCounts;
            ViewBag.IsAuthenticated = isAuthenticated;

            return View(vouchers);
        }

        // POST: /Voucher/Claim
        [HttpPost]
        public async Task<IActionResult> Claim(int voucherId)
        {
            if (User.Identity == null || !User.Identity.IsAuthenticated)
            {
                return Json(new { success = false, requireLogin = true, message = "Vui lòng đăng nhập để lưu voucher vào ví của bạn!" });
            }

            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId))
            {
                return Json(new { success = false, requireLogin = true, message = "Không xác định được danh tính tài khoản!" });
            }

            var voucher = await _context.Vouchers.FindAsync(voucherId);
            if (voucher == null || !voucher.IsActive || (voucher.EndDate != null && voucher.EndDate < DateTime.Now))
            {
                return Json(new { success = false, message = "Voucher không tồn tại hoặc đã hết hạn!" });
            }

            if (voucher.RemainingQuantity <= 0)
            {
                return Json(new { success = false, message = "Rất tiếc, voucher này đã hết lượt thu thập!" });
            }

            var userVoucher = await _context.UserVouchers
                .FirstOrDefaultAsync(uv => uv.UserID == userId && uv.VoucherID == voucherId);

            if (userVoucher != null)
            {
                if (userVoucher.Quantity >= voucher.MaxPerUser)
                {
                    return Json(new { success = false, message = $"Bạn đã đạt số lượng tối đa ({voucher.MaxPerUser} cái) cho mã này trong ví!" });
                }

                userVoucher.Quantity += 1;
                userVoucher.ClaimedAt = DateTime.Now;
            }
            else
            {
                userVoucher = new UserVoucher
                {
                    UserID = userId,
                    VoucherID = voucherId,
                    Quantity = 1,
                    ClaimedAt = DateTime.Now
                };
                _context.UserVouchers.Add(userVoucher);
            }

            voucher.RemainingQuantity = Math.Max(0, voucher.RemainingQuantity - 1);
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = $"Đã thêm voucher [{voucher.Code}] vào kho của bạn (Hiện có: {userVoucher.Quantity}/{voucher.MaxPerUser})!",
                newQuantity = userVoucher.Quantity,
                maxPerUser = voucher.MaxPerUser,
                remaining = voucher.RemainingQuantity
            });
        }

        // POST: /Voucher/ClaimByCode
        [HttpPost]
        public async Task<IActionResult> ClaimByCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return Json(new { success = false, message = "Vui lòng nhập mã voucher!" });
            }

            var cleanCode = code.Trim().ToUpper();
            var voucher = await _context.Vouchers
                .FirstOrDefaultAsync(v => v.Code == cleanCode);

            if (voucher == null)
            {
                return Json(new { success = false, message = $"Không tìm thấy voucher nào có mã '{cleanCode}'!" });
            }

            return await Claim(voucher.VoucherID);
        }

        // GET: /Voucher/MyVouchers
        // API lấy danh sách các voucher mà user hiện tại đang sở hữu (dùng cho Giỏ hàng & Thanh toán)
        [HttpGet]
        public async Task<IActionResult> MyVouchers()
        {
            if (User.Identity == null || !User.Identity.IsAuthenticated)
            {
                return Json(new { success = true, isAuthenticated = false, vouchers = new List<object>() });
            }

            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId))
            {
                return Json(new { success = true, isAuthenticated = false, vouchers = new List<object>() });
            }

            var now = DateTime.Now;
            var list = await _context.UserVouchers
                .Include(uv => uv.Voucher)
                .Where(uv => uv.UserID == userId && uv.Quantity > 0 && uv.Voucher != null && uv.Voucher.IsActive && (uv.Voucher.EndDate == null || uv.Voucher.EndDate >= now))
                .Select(uv => new
                {
                    userVoucherId = uv.UserVoucherID,
                    voucherId = uv.VoucherID,
                    code = uv.Voucher!.Code,
                    title = uv.Voucher.Title,
                    voucherType = uv.Voucher.VoucherType, // 'PRODUCT' hoặc 'SHIPPING'
                    discountType = uv.Voucher.DiscountType, // 'FIXED' hoặc 'PERCENT'
                    discountValue = uv.Voucher.DiscountValue,
                    minOrderAmount = uv.Voucher.MinOrderAmount,
                    maxDiscount = uv.Voucher.MaxDiscount,
                    userQuantity = uv.Quantity,
                    endDate = uv.Voucher.EndDate != null ? uv.Voucher.EndDate.Value.ToString("dd/MM/yyyy") : "Vô thời hạn"
                })
                .ToListAsync();

            return Json(new { success = true, isAuthenticated = true, vouchers = list });
        }

        // GET: /Voucher/Validate?code=...&subtotal=...
        // Kiểm tra mã voucher và tính số tiền giảm giá
        [HttpGet]
        public async Task<IActionResult> Validate(string code, decimal subtotal)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return Json(new { success = false, message = "Vui lòng nhập mã voucher!" });
            }

            var cleanCode = code.Trim().ToUpper();
            var now = DateTime.Now;

            var voucher = await _context.Vouchers
                .FirstOrDefaultAsync(v => v.Code == cleanCode);

            if (voucher == null)
            {
                return Json(new { success = false, message = $"Mã voucher '{cleanCode}' không tồn tại trong hệ thống!" });
            }

            if (!voucher.IsActive || (voucher.EndDate != null && voucher.EndDate < now))
            {
                return Json(new { success = false, message = $"Mã voucher '{cleanCode}' đã hết hạn sử dụng hoặc bị vô hiệu hóa!" });
            }

            if (subtotal < voucher.MinOrderAmount)
            {
                return Json(new
                {
                    success = false,
                    message = $"Mã '{cleanCode}' chỉ áp dụng cho đơn hàng từ {voucher.MinOrderAmount:N0}₫ trở lên (Tạm tính hiện tại: {subtotal:N0}₫)."
                });
            }

            // Tính số tiền được giảm
            decimal discount = 0;
            if (voucher.VoucherType == "PRODUCT")
            {
                if (voucher.DiscountType == "PERCENT")
                {
                    discount = Math.Round(subtotal * (voucher.DiscountValue / 100m));
                    if (voucher.MaxDiscount.HasValue && voucher.MaxDiscount.Value > 0 && discount > voucher.MaxDiscount.Value)
                    {
                        discount = voucher.MaxDiscount.Value;
                    }
                }
                else
                {
                    discount = voucher.DiscountValue;
                }
            }
            else if (voucher.VoucherType == "SHIPPING")
            {
                // Giảm phí vận chuyển
                discount = voucher.DiscountValue;
            }

            return Json(new
            {
                success = true,
                voucherId = voucher.VoucherID,
                code = voucher.Code,
                title = voucher.Title,
                voucherType = voucher.VoucherType, // 'PRODUCT' hoặc 'SHIPPING'
                discountType = voucher.DiscountType,
                discountValue = voucher.DiscountValue,
                minOrderAmount = voucher.MinOrderAmount,
                discount = discount,
                message = $"Áp dụng thành công mã {voucher.Code}!"
            });
        }
    }
}
