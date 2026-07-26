using AlphaShop.Application.Common.Interfaces;
using AlphaShop.Application.Services.Interfaces;
using AlphaShop.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AlphaShop.Web.Areas.Admin.Controllers
{
    [Area(nameof(Admin))]
    public class CategoryController : Controller
    {
        //به جای اینکه مستقیما کلاس دی بی کانتکس را به کنترولر طزریق کنیم از کلاسی واسطه ای به نام کتگوری ریپازیتوی استفاده میکنیم

        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
                _categoryService.CreateCategory(category);
            }
            return View(category);
        }
    }
}
