using System.Diagnostics;
using System.Linq;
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

    public async Task<IActionResult> Index()
    {
        // 1. Lấy danh sách danh mục cho Sidebar và Chips
        ViewBag.Categories = await _context.Categories.OrderBy(c => c.CategoryID).ToListAsync();

        // 2. Lấy 4 sản phẩm bán chạy / đề xuất
        ViewBag.BestSellers = await _context.Products
            .Include(p => p.Category)
            .OrderBy(p => p.ProductID)
            .Take(4)
            .ToListAsync();

        // 3. Lấy 8 sản phẩm mới nhất (sắp xếp giảm dần theo ProductID - bao gồm sản phẩm vừa thêm từ Admin)
        var latestProducts = await _context.Products
            .Include(p => p.Category)
            .OrderByDescending(p => p.ProductID)
            .Take(8)
            .ToListAsync();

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
