using Day8_1.Models;
using Day8_1.Repos.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Day8_1.Controllers
{
    public class TrackController : Controller
    {
        private readonly ITrackRepository _trackRepository;

        public TrackController(ITrackRepository trackRepository)
        {
            _trackRepository = trackRepository;
        }
        // GET: TrackController
        public ActionResult Index()
        {
            return View(_trackRepository.GetAllTracks());
        }

        // GET: TrackController/Details/5
        public ActionResult Details(int id)
        {
            return View(_trackRepository.GetTrackById(id));
        }

        public ActionResult Create()
        {
            return View();
        }

        // POST: TrackController/Create
        [HttpPost]
        public ActionResult Create(Track track)
        {
            if (ModelState.IsValid)
            {
                _trackRepository.AddTrack(track);
                return RedirectToAction("Index");
            }
            return View(track);
        }

        // GET: TrackController/Edit/5
        public ActionResult Edit(int id)
        {
            return View(_trackRepository.GetTrackById(id));
        }

        // POST: TrackController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Track track)
        {
            if (ModelState.IsValid)
            {
                _trackRepository.UpdateTrack(track);
                return RedirectToAction("index");
            }
            return View(track);

        }

        // GET: TrackController/Delete/5
        public ActionResult Delete(int id)
        {
           _trackRepository.DeleteTrack(id);
            return RedirectToAction("index");
        }

      
    }
}
