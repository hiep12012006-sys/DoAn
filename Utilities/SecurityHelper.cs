using System.Security.Cryptography;
using System.Text;

namespace DoAn.Utilities
{
    public static class SecurityHelper
    {
        public static string HashMD5(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            using var md5 = MD5.Create();
            var bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
            var sb = new StringBuilder();
            foreach (var b in bytes)
            {
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();
        }
    }
}
