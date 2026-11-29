using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DoAn.Models;

namespace DoAn.Services
{
    /// <summary>
    /// Thông tin giá khuyến mãi đang hiệu lực của 1 sản phẩm.
    /// </summary>
    public class ActiveSale
    {
        public int ProductID { get; set; }
        public decimal SalePrice { get; set; }
        public int PromotionID { get; set; }
        public string PromotionName { get; set; } = string.Empty;
        public DateTime EndAt { get; set; }
    }

    /// <summary>
    /// Tra cứu giá Sale đang hiệu lực (Scoped: chỉ truy vấn CSDL 1 lần mỗi request).
    /// Nếu 1 sản phẩm nằm trong nhiều chương trình cùng lúc, lấy giá thấp nhất.
    /// </summary>
    public class PromotionService
    {
        private readonly DataContext _context;
        private Dictionary<int, ActiveSale>? _cache;

        public PromotionService(DataContext context)
        {
            _context = context;
        }

        public async Task<Dictionary<int, ActiveSale>> GetActiveSalesAsync()
        {
            if (_cache != null) return _cache;

            var now = DateTime.Now;
            var rows = await _context.PromotionProducts
                .Include(pp => pp.Promotion)
                .Include(pp => pp.Product)
                .Where(pp => pp.Promotion != null && pp.Promotion.IsActive && pp.Promotion.StartAt <= now && pp.Promotion.EndAt >= now)
                .ToListAsync();

            _cache = rows
                // Chỉ nhận giá Sale thực sự thấp hơn giá gốc
                .Where(pp => pp.Product != null && pp.SalePrice > 0 && pp.SalePrice < pp.Product.Price)
                .GroupBy(pp => pp.ProductID)
                .ToDictionary(
                    g => g.Key,
                    g =>
                    {
                        var best = g.OrderBy(x => x.SalePrice).First();
                        return new ActiveSale
                        {
                            ProductID = best.ProductID,
                            SalePrice = best.SalePrice,
                            PromotionID = best.PromotionID,
                            PromotionName = best.Promotion!.PromotionName,
                            EndAt = best.Promotion!.EndAt
                        };
                    });

            return _cache;
        }

        public async Task<ActiveSale?> GetSaleAsync(int productId)
        {
            var sales = await GetActiveSalesAsync();
            return sales.TryGetValue(productId, out var s) ? s : null;
        }

        /// <summary>Giá bán thực tế = giá Sale (nếu đang khuyến mãi) hoặc giá gốc.</summary>
        public async Task<decimal> GetEffectivePriceAsync(Products product)
        {
            var sale = await GetSaleAsync(product.ProductID);
            return sale?.SalePrice ?? product.Price;
        }
    }
}
