using Microsoft.AspNetCore.Mvc;
using GolfCast_JacksonWilliams_MIST450sec1.Models;

namespace GolfCast_JacksonWilliams_MIST450sec1.Controllers
{
    public class GolfCourseController : Controller
    {
        private readonly GolfDbContext _context;

        public GolfCourseController(GolfDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? searchString)
        {
            var courses = _context.GolfCourses.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                courses = courses.Where(g =>
                    g.Name.Contains(searchString) ||
                    g.Location.Contains(searchString) ||
                    g.CourseType.Contains(searchString));
            }

            ViewBag.SearchString = searchString;

            return View(courses.ToList());
        }
        public IActionResult Details(int id)
        {
            var golfCourse = _context.GolfCourses.Find(id);

            if (golfCourse == null)
            {
                return NotFound();
            }

            return View(golfCourse);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var golfCourse = _context.GolfCourses.Find(id);

            if (golfCourse == null)
            {
                return NotFound();
            }

            return View(golfCourse);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, GolfCourse golfCourse)
        {
            if (id != golfCourse.CourseId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.GolfCourses.Update(golfCourse);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(golfCourse);
        }
        

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var golfCourse = _context.GolfCourses.Find(id);

            if (golfCourse == null)
            {
                return NotFound();
            }

                return View(golfCourse);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var golfCourse = _context.GolfCourses.Find(id);

            if (golfCourse == null)
            {
                return NotFound();
            }

            _context.GolfCourses.Remove(golfCourse);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(GolfCourse golfCourse)
        {
            if (ModelState.IsValid)
            {
                _context.GolfCourses.Add(golfCourse);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(golfCourse);
        }
    }
}