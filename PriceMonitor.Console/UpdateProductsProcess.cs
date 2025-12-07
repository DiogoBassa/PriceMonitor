using PriceMonitor.Console.Console.Context.Interfaces;
using PriceMonitor.Console.Context.Interfaces;
using PriceMonitor.Console.Models;
using PriceMonitor.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriceMonitor.Console.Console
{
    public class UpdateProductsProcess
    {
        private readonly IMainDBRepository _mainDBRepository;
        private readonly IKabumRepository _kabumRepository;

        public UpdateProductsProcess(IMainDBRepository mainDBRepository, IKabumRepository kabumRepository)
        {
            _mainDBRepository = mainDBRepository ?? throw new ArgumentNullException(nameof(mainDBRepository));
            _kabumRepository = kabumRepository ?? throw new ArgumentNullException(nameof(kabumRepository));
        }

        public async Task RunAsync()
        {
            var listToSend = new List<SendProducts>();

            var kabumProductsToUpdate = await _kabumRepository.GetProductsToUpdate();

            if (kabumProductsToUpdate.Any())
            {
                var updatedProducts = await _kabumRepository.UpdateAndSendTargetValues(kabumProductsToUpdate);
                listToSend.AddRange(updatedProducts);
            }

            foreach (var notification in listToSend)
            {
                Utils.Utils.SendNotifications(notification.Name,notification.Email,notification.Phone,notification.Price);
            }
        }
    }

}
