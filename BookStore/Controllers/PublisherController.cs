using BookStore.Models;
using BookStore.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace BookStore.Controllers
{
    public class PublisherController : Controller
    {
        private readonly IPublisherService _publisherService;

        public PublisherController(IPublisherService publisherService)
        {
            _publisherService = publisherService;
        }

        public IActionResult Index(string name, string city)
        {
            var publishers = _publisherService.GetAllPublishers().ToList();

            if (!string.IsNullOrWhiteSpace(name))
                publishers = publishers.Where(p => p.Name.ToLower().Contains(name.ToLower())).ToList();

            if (!string.IsNullOrWhiteSpace(city))
                publishers = publishers.Where(p => p.City.ToLower().Contains(city.ToLower())).ToList();

            ViewBag.SelectedName = name;
            ViewBag.SelectedCity = city;

            return View(publishers);
        }

        public IActionResult Details(int id)
        {
            var publisher = _publisherService.GetPublisherById(id);
            if (publisher == null) return NotFound();
            return View(publisher);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PublisherModel publisher)
        {
            if (ModelState.IsValid)
            {
                _publisherService.AddPublisher(publisher);
                return RedirectToAction("Index");
            }
            return View(publisher);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var publisher = _publisherService.GetPublisherById(id);
            if (publisher == null) return NotFound();
            return View(publisher);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(PublisherModel publisher)
        {
            if (ModelState.IsValid)
            {
                _publisherService.UpdatePublisher(publisher);
                return RedirectToAction("Index");
            }
            return View(publisher);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var publisher = _publisherService.GetPublisherById(id);
            if (publisher == null) return NotFound();
            return View(publisher);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _publisherService.DeletePublisher(id);
            return RedirectToAction("Index");
        }
    }
}