using System;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace DoAn.Utilities
{
    public static class AvatarHelper
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
        public const long MaxAvatarBytes = 5 * 1024 * 1024; // 5 MB

        public static int GetCurrentUserId(ClaimsPrincipal user)
        {
            var idStr = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(idStr, out int id) ? id : 0;
        }

        public static string? GetAvatarUrl(IWebHostEnvironment env, int userId)
        {
            if (userId <= 0 || string.IsNullOrEmpty(env.WebRootPath)) return null;

            var dir = Path.Combine(env.WebRootPath, "uploads", "avatars");
            if (!Directory.Exists(dir)) return null;

            var match = Directory.GetFiles(dir, $"user_{userId}_*.*")
                .Concat(Directory.GetFiles(dir, $"user_{userId}.*"))
                .OrderByDescending(File.GetLastWriteTimeUtc)
                .FirstOrDefault();

            return match != null ? "/uploads/avatars/" + Path.GetFileName(match) : null;
        }

        public static void DeleteAvatar(IWebHostEnvironment env, int userId)
        {
            if (userId <= 0 || string.IsNullOrEmpty(env.WebRootPath)) return;

            var dir = Path.Combine(env.WebRootPath, "uploads", "avatars");
            if (!Directory.Exists(dir)) return;

            var files = Directory.GetFiles(dir, $"user_{userId}_*.*")
                .Concat(Directory.GetFiles(dir, $"user_{userId}.*"));

            foreach (var file in files)
            {
                try { File.Delete(file); } catch { /* Bỏ qua nếu file đang bị khóa tạm thời */ }
            }
        }

        public static async Task<(bool Success, string? ErrorMessage, string? Url)> SaveAvatarAsync(
            IWebHostEnvironment env, int userId, IFormFile file)
        {
            if (userId <= 0)
                return (false, "Không xác định được tài khoản người dùng.", null);

            if (file == null || file.Length == 0)
                return (false, "Vui lòng chọn một tệp ảnh hợp lệ.", null);

            if (file.Length > MaxAvatarBytes)
                return (false, "Dung lượng ảnh tối đa là 5 MB.", null);

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
                return (false, "Chỉ chấp nhận ảnh định dạng .jpg, .jpeg, .png, .webp hoặc .gif.", null);

            var dir = Path.Combine(env.WebRootPath, "uploads", "avatars");
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            DeleteAvatar(env, userId);

            var fileName = $"user_{userId}_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}{ext}";
            var fullPath = Path.Combine(dir, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return (true, null, "/uploads/avatars/" + fileName);
        }
    }
}
