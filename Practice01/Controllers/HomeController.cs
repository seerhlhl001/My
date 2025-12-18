using Microsoft.AspNetCore.Mvc;
using Practice01.Models;
using Practice01.Repositories;
using Practice01.Servicies;
using System.Diagnostics;

namespace Practice01.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IOrdersService _ordersService;
        private readonly NorthWindContext _northWindContext;

        public HomeController(ILogger<HomeController> logger, IOrdersService ordersService, NorthWindContext northWindContext)
        {
            _logger = logger;
            _ordersService = ordersService;
            _northWindContext = northWindContext;
        }

        public IActionResult Index()
        {            
            var orders = _ordersService.GetAll();            
            //_northWindContext.Entry(order)
            //    .Collection(o => o.OrderDetails)                                
            //    .Load();            
            return View(orders);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Orders order)
        {            
            _ordersService.Create(order);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Update(int orderID)
        {
            var order = _ordersService.Single(orderID);
            return View(order);
        }

        [HttpPost]
        public IActionResult Update(Orders order)
        {
            _ordersService.Update(order);
            return RedirectToAction("Index");

        }

        [HttpGet]
        public IActionResult Delete(int orderID)
        {
            var order = _ordersService.GetAll().FirstOrDefault(o => o.OrderID == orderID);
            return View(order);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteComfirmed(int orderID)
        {
            _ordersService.Delete(orderID);
            return RedirectToAction("Index");

        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
