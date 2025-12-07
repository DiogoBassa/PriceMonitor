using PriceMonitor.Console.Context.Interfaces;
using PriceMonitor.Console.Context.Kabum.Domain;
using PriceMonitor.Console.Context.MainDB;
using PriceMonitor.Console.Models;
using PriceMonitor.Utils;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace PriceMonitor.Console.Context.Kabum
{
    public class KabumRepository : IKabumRepository
    {
        public async Task<Dictionary<int, string>> GetProductsToUpdate()
        {
            using (var _context = new KabumContext())
            {
                return _context.ItensPriceHistories.Where(x => x.ProductID == 922662).ToDictionary(x => x.ProductID, x => x.Supplier);

                //return _context.ItensPriceHistories.Where(x => x.NextRun == DateTime.Now || x.NextRun < DateTime.Now).ToDictionary(x => x.ProductID, x => x.Supplier);
            }
        }

        //ADICIONAR CAMPOS PARA DEFINIR VALOR DA MARGIN
        public async Task<List<SendProducts>> UpdateAndSendTargetValues(Dictionary<int, string> productsToUpdate)
        {
            var result = new List<SendProducts>();

            using (var kabumContext = new KabumContext())
            using (var mainDbContext = new MainDBContext())
            {
                foreach (var item in productsToUpdate)
                {
                    int productId = item.Key;
                    string productUrl = item.Value;

                    var scraped = Utils.Utils.GetProductFromScrape(productId, productUrl);

                    if (scraped == null || scraped.Result == null)
                        continue;

                    var scrapedPrice = scraped.Result.Price;

                    var dbProduct = await kabumContext.ItensPriceHistories
                        .FirstOrDefaultAsync(x => x.ProductID == productId);

                    if (dbProduct == null)
                        continue;

                    DateTime nextRun = DateTime.Now;

                    switch (dbProduct.Frequency)
                    {
                        case "Hour":
                            nextRun = nextRun.AddHours(1);
                            break;

                        case "Day":
                            nextRun = nextRun.AddDays(1);
                            break;
                    }

                    var lastPrice = dbProduct.Price;
                    dbProduct.LastPrice = lastPrice;
                    dbProduct.Price = scrapedPrice;

                    if (scrapedPrice > dbProduct.MaximumPrice)
                        dbProduct.MaximumPrice = scrapedPrice;

                    if (scrapedPrice < dbProduct.MinimumPrice)
                        dbProduct.MinimumPrice = scrapedPrice;

                    if (lastPrice > 0)
                    {
                        var pct = ((scrapedPrice - lastPrice) / lastPrice) * 100m;
                        dbProduct.PriceVariantPct = pct.ToString("0.##");
                    }

                    dbProduct.LastRun = DateTime.Now;
                    dbProduct.NextRun = nextRun;

                    await kabumContext.SaveChangesAsync();

                    var notificationList = await mainDbContext.UserNotifications.Where(x =>x.ProductID == productId && (x.AllNotifications || x.TargetPrice == scrapedPrice)).ToListAsync();

                    if (notificationList.Any())
                    {
                        foreach(var notify in notificationList)
                        {
                            if (!string.IsNullOrWhiteSpace(notify.Email))
                            {
                                result.Add(new SendProducts
                                {
                                    Price = scrapedPrice,
                                    Email = notify.Email,
                                    Name = scraped.Result.ProductName
                                });
                            }

                            if (!string.IsNullOrWhiteSpace(notify.Phone))
                            {
                                result.Add(new SendProducts
                                {
                                    Price = scrapedPrice,
                                    Phone = notify.Phone,
                                    Name = scraped.Result.ProductName
                                });
                            }
                        }
                
                    }
                }
            }

            return result;
        }



    }
}
