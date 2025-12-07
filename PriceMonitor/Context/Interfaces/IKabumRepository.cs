using PriceMonitor.Models.Generics;
using PriceMonitor.Models.Kabum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriceMonitor.Context.Interfaces
{
    public interface IKabumRepository
    {
        Task<bool> InsertNewProduct(ProductToInsert product, int productID);
        Task<bool> VerifyProduct(int productID);
    }
}
