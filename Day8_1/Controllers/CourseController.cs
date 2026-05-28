using Day8_1.Models;
using Day8_1.Repos.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Day8_1.Controllers
{
    public class CourseController : Controller
    {

        private readonly ICourseRepository _courseRepository;

        public CourseController(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }
        // GET: CourseController
        public ActionResult Index()
        {
            return View(_courseRepository.GetAllCourses());
        }

        // GET: CourseController/Details/5
        public ActionResult Details(int id)
        {
            return View(_courseRepository.GetCourseById(id));
        }

        // GET: CourseController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CourseController/Create
        [HttpPost]
        public ActionResult Create(Course course)
        {
            if (ModelState.IsValid)
            {
                _courseRepository.AddCourse(course);
                return RedirectToAction("index");
            }
            return View(course);
        }

        // GET: CourseController/Edit/5
        public ActionResult Edit(int id)
        {
            return View(_courseRepository.GetCourseById(id));
        }

        // POST: CourseController/Edit/5
        [HttpPost]
        public ActionResult Edit(Course course)
        {
            if (ModelState.IsValid)
            {
                _courseRepository.UpdateCourse(course);
                return RedirectToAction("index");
            }
            return View(course);
        }

        // GET: CourseController/Delete/5
        public ActionResult Delete(int id)
        {
            _courseRepository.DeleteCourse(id);
            return RedirectToAction("index");
        }
    }
}
