using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAn.Models;

namespace DoAn.Controllers
{
    public class NotificationController : Controller
    {
        private readonly DataContext _context;

        public NotificationController(DataContext context)
        {
            _context = context;
        }

        // POST: /Notification/MarkAdminRead
        [HttpPost]
        public async Task<IActionResult> MarkAdminRead()
        {
            var unread = await _context.Notifications
                .Where(n => n.TargetRole == "Admin" && !n.IsRead)
                .ToListAsync();

            foreach (var n in unread)
            {
                n.IsRead = true;
            }
            await _context.SaveChangesAsync();
            return Json(new { success = true, markedCount = unread.Count });
        }

        // POST: /Notification/MarkCustomerRead
        [HttpPost]
        public async Task<IActionResult> MarkCustomerRead()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdClaim, out int currentUserId) && currentUserId > 0)
            {
                var unread = await _context.Notifications
                    .Where(n => n.UserID == currentUserId && !n.IsRead)
                    .ToListAsync();

                foreach (var n in unread)
                {
                    n.IsRead = true;
                }
                await _context.SaveChangesAsync();
                return Json(new { success = true, markedCount = unread.Count });
            }
            return Json(new { success = false, message = "Chưa đăng nhập" });
        }
    }
}
