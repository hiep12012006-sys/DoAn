using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAn.Models;

namespace DoAn.Controllers
{
    public class PostController : Controller
    {
        private readonly DataContext _context;

        public PostController(DataContext context)
        {
            _context = context;
        }

        // GET: /baiviet
        [Route("baiviet")]
        public async Task<IActionResult> Index()
        {
            var posts = await _context.Posts
                .Where(p => p.IsActive)
                .OrderBy(p => p.PostOrder ?? 999)
                .ThenByDescending(p => p.CreatedAt)
                .ToListAsync();

            ViewBag.Categories = await _context.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.CategoryID)
                .ToListAsync();
            return View(posts);
        }

        // GET: /baiviet/chitiet/5
        [Route("baiviet/chitiet/{id}")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var post = await _context.Posts.FirstOrDefaultAsync(p => p.PostID == id && p.IsActive);
            if (post == null) return NotFound();

            ViewBag.RelatedPosts = await _context.Posts
                .Where(p => p.PostID != id && p.IsActive)
                .OrderByDescending(p => p.CreatedAt)
                .Take(4)
                .ToListAsync();

            ViewBag.Categories = await _context.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.CategoryID)
                .ToListAsync();
            return View(post);
        }
    }
}
