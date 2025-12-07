using log4net.Core;
using PriceMonitor.Context;
using PriceMonitor.Context.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using log4net;
using System.Threading.Tasks;

namespace PriceMonitor.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILog _logger;

        public HomeController()
        {
            _logger = LogManager.GetLogger("GeneralLogger");
        }

        public async Task<ActionResult> Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}