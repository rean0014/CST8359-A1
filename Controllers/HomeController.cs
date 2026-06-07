using Assignment1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Assignment1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private static List<Event> _events = new List<Event>
        {
            new Event
            {
                Id = 1,
                Title = "Tulip Festival",
                Date = new DateTime(2026, 05, 08),
                Location = "Commissioners Park",
                Attendees = new List<Attendee>()
            },
            new Event
            {
                Id = 2,
                Title = "Ribfest",
                Date = new DateTime(2026, 5, 27),
                Location = "Sparks Street",
                Attendees = new List<Attendee>()
            },
            new Event
            {
                Id = 3,
                Title = "Ferrari Festival",
                Date = new DateTime(2026, 6, 19),
                Location = "Preston Street",
                Attendees = new List<Attendee>()
            }
        };

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult EventManager()
        {
            return View(_events);
        }

        public IActionResult ManageAttendees(int id)
        {
            var ev = _events.FirstOrDefault(e => e.Id == id);
            if (ev == null) return NotFound();

            ViewData["EventTitle"] = ev.Title;
            return View(ev);
        }

        [HttpPost]
        public IActionResult ManageAttendees(int id, string name, string email)
        {
            var ev = _events.FirstOrDefault(e => e.Id == id);
            if (ev == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(email))
            {
                ev.Attendees.Add(new Attendee { Name = name, Email = email });
            }

            return RedirectToAction("ManageAttendees", new { id });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
