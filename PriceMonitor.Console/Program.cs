using PriceMonitor.Console.Context.Kabum;
using PriceMonitor.Console.Context.MainDB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriceMonitor.Console.Console
{
    internal class Program
    {
        static void Main(string[] args)
        {

            var mainDBRepository = new MainDBRepository();
            var kabumDBRepository = new KabumRepository();

            var updateProductsProcess = new UpdateProductsProcess(mainDBRepository, kabumDBRepository);
            updateProductsProcess.RunAsync().GetAwaiter().GetResult();
        }
    }
}
