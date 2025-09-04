using LearnFlow_AspMVC.Data;
using LearnFlow_AspMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace LearnFlow_AspMVC.Controllers
{
    public class TipController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TipController(ApplicationDbContext context)
        {
            _context = context;
        }


        public IActionResult Index()
        {
            IEnumerable<Tip> tips = _context.Tips.ToList();
            return View(tips);

        }
    }
}
