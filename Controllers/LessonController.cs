using LearnFlow_AspMVC.Data;
using LearnFlow_AspMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace LearnFlow_AspMVC.Controllers
{
    public class LessonController : Controller
    {
        private readonly ApplicationDbContext _context;
        public LessonController(ApplicationDbContext context)
        {
            _context = context;
        }


        public IActionResult Index()
        {
            IEnumerable<Lesson> lessons = _context.Lessons.ToList();
            return View(lessons);
        }
    }
}
