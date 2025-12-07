using PriceMonitor.Context.Interfaces;
using PriceMonitor.Context.Kabum.Domain;
using PriceMonitor.Models.Kabum;
using PriceMontior.Utils;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace PriceMonitor.Context.Kabum
{
    public class KabumRepository : IKabumRepository
    {
        public async Task<bool> InsertNewProduct(ProductToInsert product, int productID)
        {
            var scrapedProduct = await Utils.GetProductFromScrape(productID, product.SupplierName);
            var nextRun = DateTime.Now;

            switch (product.UpdateFrequency)
            {
                case "Hour":
                    nextRun.AddHours(1);
                    break;
                case "Daily":
                    nextRun.AddDays(1);
                    break;
                default:
                    nextRun.AddMonths(1);
                    break;
            }

            using (var _context = new KabumContext())
            {
                _context.ItensPriceHistories.Add(new ItensPriceHistory
                {
                    Name = scrapedProduct.ProductName,
                    ProductID = productID,
                    Url = product.ProductURL,
                    Price = scrapedProduct.Price,
                    LastPrice = scrapedProduct.Price,
                    MaximumPrice = scrapedProduct.Price,
                    MinimumPrice = scrapedProduct.Price,
                    ProductImage = scrapedProduct.ProductImageURL,
                    Frequency = product.UpdateFrequency,
                    LastRun = DateTime.Now,
                    NextRun = nextRun
                });

                return await _context.SaveChangesAsync() > 0;
            }
        }

        public async Task<bool> VerifyProduct(int productID)
        {
            using(var _context = new KabumContext())
            {
                return _context.ItensPriceHistories.Where(x => x.ProductID == productID).Any();
            }
        }
    }
}