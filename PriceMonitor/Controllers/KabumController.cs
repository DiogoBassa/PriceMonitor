using log4net;
using PriceMonitor.Context.Interfaces;
using PriceMonitor.Models.Kabum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace PriceMonitor.Controllers
{
    public class KabumController : Controller
    {
        private readonly ILog _logger;

        private readonly IKabumRepository _kabumRepository;
        private readonly IMainDBRepository _mainDBRepository;

        public KabumController(IKabumRepository kabumRepository, IMainDBRepository mainDBRepository)
        {
            _kabumRepository = kabumRepository;
            _mainDBRepository = mainDBRepository;
        }

        public ActionResult Create()
        {
            ViewBag.ActiveSuppliers = _mainDBRepository.GetActiveSuppliers();
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> InsertNewProduct(ProductToInsert product)
        {
            try
            {
                int productId = int.TryParse(Regex.Match(product.ProductURL ?? "", @"produto/(\d+)", RegexOptions.IgnoreCase).Groups[1].Value, out var id) ? id : 0;
                var productName = Regex.Match(product.ProductURL, @"produto/\d+/([^/]+)", RegexOptions.IgnoreCase).Groups[1].Value;


                if (productId == 0)
                    return Json(new { success = false, message = "Invalid URL" });

                var productAlreadyExists = await _kabumRepository.VerifyProduct(productId);
                if (productAlreadyExists)
                    return Json(new { success = false, message = "This product already exists on monitor, active the notification." });


                bool result = await _kabumRepository.InsertNewProduct(product, productId);

                if (result)
                    _mainDBRepository.CreateUserReminder(product, productId);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error trying to insert product" });
            }

        }


    }
}