using PriceMonitor.Console.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriceMonitor.Console.Context.Interfaces
{
    public interface IKabumRepository
    {
        Task<Dictionary<int, string>> GetProductsToUpdate();
        Task<List<SendProducts>> UpdateAndSendTargetValues(Dictionary<int, string> productsToUpdate);
    }
}
