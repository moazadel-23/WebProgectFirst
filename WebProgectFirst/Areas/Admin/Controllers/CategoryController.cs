using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebProgectFirst.Models;

namespace WebProgectFirst.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        ApplactionDBContext _Context = new();
        public IActionResult Index()
        {
            var category = _Context.Categories.AsNoTracking().AsQueryable();
            //filter

            return View(category.AsEnumerable());
        }

        public IActionResult CreateCategory()
        {
            var data = _Context.Categories.AsNoTracking().AsQueryable();
            return View(data.AsEnumerable());
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Category category)
        {
            _Context.Categories.Add(category);
            _Context.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var category = _Context.Categories.FirstOrDefault(e => e.Id == id);
            if (category == null)
                return NotFound();
            return View(category);
        }
        [HttpPost]
        public IActionResult Edit(Category category)
        {
            _Context.Categories.Update(category);
            _Context.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult delete(int id)
        {
            var category = _Context.Categories.FirstOrDefault(e => e.Id == id);
            if (category is null)
                return NotFound();
            _Context.Categories.Remove(category);
            _Context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

    }

}
