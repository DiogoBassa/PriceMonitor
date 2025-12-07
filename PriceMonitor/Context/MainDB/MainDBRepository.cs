using Microsoft.Playwright;
using PriceMonitor.Context.Interfaces;
using PriceMonitor.Context.Kabum.Domain;
using PriceMonitor.Context.MainDB;
using PriceMonitor.Models.Generics;
using PriceMonitor.Context.MainDB.Domain;
using PriceMonitor.Models.Kabum;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace PriceMonitor.Context.MainDB
{
    public class MainDBRepository : IMainDBRepository
    {
        public async Task<List<string>> GetActiveSuppliers()
        {
            using (var _context = new MainDBContext())
            {
                return _context.ScrapeConfig.Where(x => x.Active).Select(x => x.Name).ToList();
            }

        }


        public async void CreateUserReminder(ProductToInsert product, int productID)
        {
            using (var _context = new MainDBContext())
            {
                bool isEmail = product.ContactInfo.Contains("@") ? true : false;
              
                _context.UserNotifications.Add(new UserNotifications
                {
                    ProductID = productID,
                    Supplier = product.SupplierName,
                    Email = isEmail ? product.ContactInfo : null,
                    Phone = !isEmail ? product.ContactInfo : null,
                    AllNotifications = product.AllNotifications,
                    Active = true
                });

                await _context.SaveChangesAsync();
            }
        }
    }
}