using Microsoft.AspNetCore.Mvc;
using SportsStore.Models;

namespace SportsStore.Controllers
{
    public class CategoryController : Controller
    {
        private readonly IStoreRepository repository;

        public CategoryController(IStoreRepository repo)
        {
            repository = repo;
        }

        public ViewResult Menu(string? category = null)
        {
            ViewBag.SelectedCategory = category;

            var categories = repository.Products
                .Select(x => x.Category)
                .Distinct()
                .OrderBy(x => x);

            return View(categories);
        }
    }
}
