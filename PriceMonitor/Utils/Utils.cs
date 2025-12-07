using Microsoft.Playwright;
using PriceMonitor.Context.MainDB;
using PriceMonitor.Models.Generics;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace PriceMontior.Utils
{
    public class Utils
    {
        public static async Task<ScrapedProduct> GetProductFromScrape(int productId, string supplier)
        {
            using (var _context = new MainDBContext())
            {
                var scrapeConfig = _context.ScrapeConfig.Where(x => x.Name.ToUpper() == supplier.ToUpper()).FirstOrDefault();
                var playwright = await Playwright.CreateAsync();

                var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
                {
                    Headless = true
                });

                var page = await browser.NewPageAsync();

                var url = scrapeConfig.DefaultUrl + productId;
                await page.GotoAsync(url);

                await page.WaitForSelectorAsync(scrapeConfig.HtmlSelector);

                string imageUrl = await page.QuerySelectorAsync("img.object-contain").Result.GetAttributeAsync("src");
                string productTitle = await page.QuerySelectorAsync("img.object-contain").Result.GetAttributeAsync("title");
                string priceText = await page.InnerTextAsync(scrapeConfig.HtmlSelector);

                var convertedPrice = decimal.Parse(priceText.Replace("R$", "").Trim(), new CultureInfo("pt-BR"));
                await browser.CloseAsync();

                playwright.Dispose();

                return new ScrapedProduct { Price = convertedPrice, ProductName = productTitle, ProductImageURL = imageUrl };
            }
        }
    }
}