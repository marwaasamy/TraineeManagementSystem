using Day8_1.Models;
using Day8_1.Repos.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Day8_1.Controllers
{
    public class TraineeCourseController : Controller
    {
        private readonly ITraineeCourseRepository _traineeCourseRepository;
        private readonly ITraineeRepository _traineeRepository;
        private readonly ICourseRepository _courseRepository;

        public TraineeCourseController(ITraineeCourseRepository traineeCourseRepository
            ,ITraineeRepository traineeRepository, ICourseRepository courseRepository)
        {
            _traineeCourseRepository = traineeCourseRepository;
            _traineeRepository = traineeRepository;
            _courseRepository = courseRepository;
        }


        public ActionResult Index()
        {
           
            return View(_traineeCourseRepository.GetAllTraineeCourses());
        }

        public ActionResult Details(int TraineeId,int CourseId)
        {
            return View(_traineeCourseRepository.GetTraineeCourseById(TraineeId,CourseId));
        }

        public ActionResult Create()
        {
            ViewBag.trainees = _traineeRepository.GetAllTrainees();
            ViewBag.courses = _courseRepository.GetAllCourses();
            return View();
        }

        // POST: TraineeCourseController/Create
        [HttpPost]
        public ActionResult Create(TraineeCourse traineeCourse)
        {
            var valid = _traineeCourseRepository.GetTraineeCourseById(traineeCourse.TraineeId, traineeCourse.CourseId);
            if(valid != null)
            {
                ModelState.AddModelError("Exist","Already Exists");
            }
            if (ModelState.IsValid)
            {
                _traineeCourseRepository.AddTraineeCourse(traineeCourse);
                return RedirectToAction("Index");
            }
            ViewBag.trainees = _traineeRepository.GetAllTrainees();
            ViewBag.courses = _courseRepository.GetAllCourses();
            return View(traineeCourse);
        }

        // GET: TraineeCourseController/Edit/5
        public ActionResult Edit(int TraineeId,int CourseId)
        {
         
            return View(_traineeCourseRepository.GetTraineeCourseById(TraineeId, CourseId));
        }

        // POST: TraineeCourseController/Edit/5
        [HttpPost]
        public ActionResult Edit(TraineeCourse traineeCourse)
        {
            if (ModelState.IsValid)
            {
                _traineeCourseRepository.updateTraineeCourse(traineeCourse);
                return RedirectToAction("Index");
            }
            return View(traineeCourse);

        }

        // GET: TraineeCourseController/Delete/5
        public ActionResult Delete(int TraineeId,int CourseId)
        {
            _traineeCourseRepository.RemoveTraineeCourse(TraineeId, CourseId);
            return RedirectToAction("Index");
        }


    }
}
