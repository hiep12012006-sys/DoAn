using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAn.Models;

namespace DoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Staff")]
    public class OrdersController : Controller
    {
        private readonly DataContext _context;

        public OrdersController(DataContext context)
        {
            _context = context;
        }

        // GET: /Admin/Orders
        public async Task<IActionResult> Index(string? search, string? status, DateTime? fromDate, DateTime? toDate)
        {
            // Thống kê tổng quan cho các cards
            ViewBag.TotalOrders = await _context.Orders.CountAsync();
            ViewBag.ProcessingOrders = await _context.Orders.CountAsync(o => o.Status == "Đang xử lý");
            ViewBag.DeliveringOrders = await _context.Orders.CountAsync(o => o.Status == "Đang giao hàng");
            ViewBag.CompletedOrders = await _context.Orders.CountAsync(o => o.Status == "Hoàn thành");
            ViewBag.CompletedRevenue = await _context.Orders
                .Where(o => o.Status == "Hoàn thành")
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

            var query = _context.Orders
                .Include(o => o.OrderItems)
                .Include(o => o.User)
                .AsQueryable();

            // Tìm kiếm theo Mã đơn, Họ tên người nhận, SĐT
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(o => o.OrderCode.ToLower().Contains(term) ||
                                         o.ReceiverName.ToLower().Contains(term) ||
                                         o.ReceiverPhone.Contains(term));
                ViewBag.Search = search;
            }

            // Lọc theo trạng thái
            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(o => o.Status == status);
                ViewBag.CurrentStatus = status;
            }

            // Lọc theo ngày đặt
            if (fromDate.HasValue)
            {
                query = query.Where(o => o.OrderDate >= fromDate.Value.Date);
                ViewBag.FromDate = fromDate.Value.ToString("yyyy-MM-dd");
            }
            if (toDate.HasValue)
            {
                var endOfDay = toDate.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(o => o.OrderDate <= endOfDay);
                ViewBag.ToDate = toDate.Value.ToString("yyyy-MM-dd");
            }

            var orders = await query
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        // Action phụ trợ cho Sub-menu "Đơn chờ xác nhận"
        public IActionResult Pending()
        {
            return RedirectToAction(nameof(Index), new { status = "Chờ xác nhận" });
        }

        // GET: /Admin/Orders/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.OrderID == id);

            if (order == null)
            {
                TempData["Error"] = "Không tìm thấy đơn hàng yêu cầu.";
                return RedirectToAction(nameof(Index));
            }

            return View(order);
        }

        // POST: /Admin/Orders/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status, string? returnUrl)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                TempData["Error"] = "Không tìm thấy đơn hàng để cập nhật.";
                return RedirectToAction(nameof(Index));
            }

            var oldStatus = order.Status;
            order.Status = status;

            // Nếu đơn hàng bị hủy, hoàn lại số lượng tồn kho cho sản phẩm
            if (status == "Đã hủy" && oldStatus != "Đã hủy")
            {
                var items = await _context.OrderItems.Where(oi => oi.OrderID == id).ToListAsync();
                foreach (var item in items)
                {
                    var product = await _context.Products.FindAsync(item.ProductID);
                    if (product != null)
                    {
                        product.StockQuantity += item.Quantity;
                    }
                }
            }

            // Gửi thông báo cho khách hàng khi Admin đổi trạng thái
            if (order.UserID > 0)
            {
                if (status == "Đang giao hàng" && oldStatus != "Đang giao hàng")
                {
                    _context.Notifications.Add(new Notification
                    {
                        UserID = order.UserID,
                        TargetRole = "Customer",
                        Title = $"Hàng đang ship (#{order.OrderCode})",
                        Message = $"Đơn hàng #{order.OrderCode} đã được bàn giao cho Shipper và đang trên đường tới bạn. Vui lòng chuẩn bị nhận hàng nhé!",
                        Link = "/Account/Profile?tab=orders",
                        Type = "Shipping",
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    });
                }
                else if (status == "Hoàn thành" && oldStatus != "Hoàn thành")
                {
                    _context.Notifications.Add(new Notification
                    {
                        UserID = order.UserID,
                        TargetRole = "Customer",
                        Title = $"Đơn hàng giao thành công (#{order.OrderCode})",
                        Message = $"Đơn hàng #{order.OrderCode} đã giao thành công. Cảm ơn bạn đã mua sắm tại Tạp Hóa Nhà Mình!",
                        Link = "/Account/Profile?tab=orders",
                        Type = "Received",
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    });
                }
                else if (status == "Đã hủy" && oldStatus != "Đã hủy")
                {
                    _context.Notifications.Add(new Notification
                    {
                        UserID = order.UserID,
                        TargetRole = "Customer",
                        Title = $"Đơn hàng đã hủy (#{order.OrderCode})",
                        Message = $"Đơn hàng #{order.OrderCode} đã được hủy bởi quản trị viên cửa hàng.",
                        Link = "/Account/Profile?tab=orders",
                        Type = "Cancelled",
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    });
                }
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã cập nhật trạng thái đơn #{order.OrderCode} sang [{status}] thành công!";

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction(nameof(Details), new { id = id });
        }

        // GET: /Admin/Orders/Print/5
        public async Task<IActionResult> Print(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.OrderID == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: /Admin/Orders/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.OrderID == id);

            if (order != null)
            {
                _context.OrderItems.RemoveRange(order.OrderItems);
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã xóa đơn hàng #{order.OrderCode} thành công.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
