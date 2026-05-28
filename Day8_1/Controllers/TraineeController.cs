using Day8_1.Models;
using Day8_1.Repos.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Day8_1.Controllers
{
    public class TraineeController : Controller
    {
        private readonly ITraineeRepository _traineeRepository;
        private readonly ITrackRepository _trackRepository;

        public TraineeController(ITraineeRepository traineeRepository,ITrackRepository trackRepository)
        {
            _traineeRepository = traineeRepository;
            _trackRepository = trackRepository;
        }
        public ActionResult Index()
        {
            return View(_traineeRepository.GetAllTrainees());
        }

        // GET: TraineeController/Details/5
        public ActionResult Details(int id)
        {
            return View(_traineeRepository.GetTraineeById(id));
        }

        // GET: TraineeController/Create
        public ActionResult Create()
        {
            ViewBag.tracks = _trackRepository.GetAllTracks();
            return View();
        }

        // POST: TraineeController/Create
        [HttpPost]
        public ActionResult Create(Trainee trainee)
        {
            if (ModelState.IsValid)
            {
                _traineeRepository.AddTrainee(trainee);
                return RedirectToAction("Index");
            }
            ViewBag.tracks = _trackRepository.GetAllTracks();
            return View(trainee);
        }

        // GET: TraineeController/Edit/5
        public ActionResult Edit(int id)
        {
            ViewBag.tracks = _trackRepository.GetAllTracks();
            return View(_traineeRepository.GetTraineeById(id));
        }

        // POST: TraineeController/Edit/5
        [HttpPost]
        public ActionResult Edit(Trainee trainee)
        {
            if (ModelState.IsValid)
            {
                _traineeRepository.UpdateTrainee(trainee);
                return RedirectToAction("Index");
            }
            ViewBag.tracks = _trackRepository.GetAllTracks();
            return View(trainee);
        }

        // GET: TraineeController/Delete/5
        public ActionResult Delete(int id)
        {
            _traineeRepository.DeleteTrainee(id);
            return RedirectToAction("Index");
        }

    }
}
