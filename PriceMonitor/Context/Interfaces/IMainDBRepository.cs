using PriceMonitor.Models.Generics;
using PriceMonitor.Models.Kabum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriceMonitor.Context.Interfaces
{
    public interface IMainDBRepository
    {
        Task<List<string>> GetActiveSuppliers();
        void CreateUserReminder(ProductToInsert product,int productID);
    }
}
