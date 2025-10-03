using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebProgectFirst.Models;

namespace WebProgectFirst.Areas.Customers.Controllers
{
    [Area("Customers")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private ApplactionDBContext _context = new();
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index(filterProducM filterProducM)
        {
            var product = _context.Products.Include(e => e.Category).AsQueryable();
            if(filterProducM.name is not null)
            {
            product = product.Where(e => e.Name.Contains(filterProducM.name));
            }
            if (filterProducM.minPrice is not null)
            {
                product = product.Where(e => e.Price - e.Discount * (e.Price / 100) < filterProducM.maxPrice);
            }
            if (filterProducM.maxPrice is not null)
            {
            product = product.Where(e => e.Price - e.Discount * (e.Price / 100) < filterProducM.maxPrice);
            }
            if(filterProducM.categoryId is not null)
            {
                product = product.Where(e => e.CategoryId == filterProducM.categoryId);
            }
            return View(product.AsEnumerable());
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
