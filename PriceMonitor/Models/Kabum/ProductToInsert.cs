using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PriceMonitor.Models.Kabum
{
    public class ProductToInsert
    {
        public string SupplierName { get; set; }
        public string ProductURL { get; set; }
        public string UpdateFrequency { get; set; }
        public string ContactInfo { get; set; }
        public bool AllNotifications { get; set; }
    }
}