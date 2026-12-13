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

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
