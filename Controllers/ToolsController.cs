using LearnFlow_AspMVC.Data;
using LearnFlow_AspMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace LearnFlow_AspMVC.Controllers
{
    public class ToolsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ToolsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            IEnumerable<Tools> Tools = _context.Tools.ToList();
            return View(Tools);
        }


    }
}
