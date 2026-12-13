using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAn.Models;

namespace DoAn.Controllers;

public class HomeController : Controller
{
    private readonly DataContext _context;

    public HomeController(DataContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        // 1. Lấy danh sách danh mục cho Sidebar và Chips (theo thứ tự sắp xếp và chỉ lấy đang kích hoạt)
        ViewBag.Categories = await _context.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.CategoryID)
            .ToListAsync(cancellationToken);

        // 2. Lấy 4 sản phẩm nổi bật: còn hàng và thuộc danh mục đang bật
        // (Products không có cột doanh số/lượt bán nên chọn theo ProductID tăng dần)
        ViewBag.BestSellers = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.StockQuantity > 0 && (p.Category == null || p.Category.IsActive))
            .OrderBy(p => p.ProductID)
            .Take(4)
            .ToListAsync(cancellationToken);

        // 3. Lấy Slides đang kích hoạt từ CSDL (thêm ThenBy để thứ tự ổn định khi trùng DisplayOrder)
        ViewBag.Slides = await _context.Slides
            .AsNoTracking()
            .Where(s => s.IsActive)
            .OrderBy(s => s.DisplayOrder ?? 999)
            .ThenBy(s => s.SlideID)
            .ToListAsync(cancellationToken);

        // 4. Lấy 3 bài viết tin tức mới nhất từ CSDL
        ViewBag.LatestPosts = await _context.Posts
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.PostOrder ?? 999)
            .ThenByDescending(p => p.CreatedAt)
            .Take(3)
            .ToListAsync(cancellationToken);

        // 5. Lấy 8 sản phẩm mới nhất thuộc danh mục đang bật
        var latestProducts = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.Category == null || p.Category.IsActive)
            .OrderByDescending(p => p.ProductID)
            .Take(8)
            .ToListAsync(cancellationToken);

        return View(latestProducts);
    }

    [HttpGet]
    [Route("lienhe")]
    public IActionResult Contact()
    {
        return View();
    }

    [HttpPost]
    [Route("lienhe")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(string fullName, string email, string message)
    {
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(message))
        {
            TempData["ContactError"] = "Vui lòng điền đầy đủ Họ tên, Email và Nội dung liên hệ.";
            return View();
        }

        _context.Notifications.Add(new Notification
        {
            UserID = null,
            TargetRole = "Admin",
            Title = $"Liên hệ mới từ {fullName.Trim()}",
            Message = $"Email: {email.Trim()} — Nội dung: {message.Trim()}",
            Link = "/Admin",
            Type = "Contact",
            IsRead = false,
            CreatedAt = DateTime.Now
        });
        await _context.SaveChangesAsync();

        TempData["ContactSuccess"] = "Cảm ơn bạn đã liên hệ! TapHoa247 đã nhận được thông tin và sẽ phản hồi trong thời gian sớm nhất.";
        return RedirectToAction(nameof(Contact));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
