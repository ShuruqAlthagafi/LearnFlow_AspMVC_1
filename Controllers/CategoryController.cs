using LearnFlow_AspMVC.Data;
using LearnFlow_AspMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace LearnFlow_AspMVC.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            IEnumerable<Category> categories = _context.Categories.ToList();
            return View(categories);

        }
    }
}
