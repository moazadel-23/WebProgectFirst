using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebProgectFirst.Models;

namespace WebProgectFirst.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BrandController : Controller
    {
        ApplactionDBContext _Context = new();
        public IActionResult Index()
        {
            var brand = _Context.Brands.AsNoTracking().AsQueryable();
            //filter

            return View(brand.Select(e => new
            {
                e.Id,
                e.Name,
                e.Description,
                e.Status
            }).AsEnumerable());
        }

        public IActionResult CreateBrand()
        {
            var data = _Context.Brands.AsNoTracking().AsQueryable();
            return View(data.AsEnumerable());
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Brand brand, IFormFile Img)
        {
            var fileName =Guid.NewGuid().ToString() + Path.GetExtension(Img.FileName);  // unique
            var pathFile =Path.Combine(Directory.GetCurrentDirectory(),"wwwroot\\Img",fileName);
            using(var stream = System.IO.File.OpenWrite(pathFile))
            {
                Img.CopyTo(stream);
            }
            
            _Context.Brands.Add(brand);
            _Context.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var brand = _Context.Brands.FirstOrDefault(e => e.Id == id);
            if (brand == null)
                return NotFound();
            return View(brand);
        }
        [HttpPost]
        public IActionResult Edit(Brand brand, IFormFile? Img)
        {
            _Context.Brands.Update(brand);
            _Context.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult delete(int id)
        {
            var brand = _Context.Brands.FirstOrDefault(e => e.Id == id);
            if (brand is null)
                return NotFound();
            _Context.Brands.Remove(brand);
            _Context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

    }

}
