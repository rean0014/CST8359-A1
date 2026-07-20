using Assignment1.Data;
using Assignment1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Assignment1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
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
            var events = _context.Events.Include(e => e.Attendees).ToList();
            return View(events);
        }

        public IActionResult ManageAttendees(int id)
        {
            var ev = _context.Events.Include(e => e.Attendees).FirstOrDefault(e => e.Id == id);
            if (ev == null) return NotFound();

            ViewData["EventTitle"] = ev.Title;
            return View(ev);
        }

        [HttpPost]
        public IActionResult ManageAttendees(int id, string name, string email)
        {
            var ev = _context.Events.Include(e => e.Attendees).FirstOrDefault(e => e.Id == id);
            if (ev == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(email))
            {
                var attendee = new Attendee { Name = name, Email = email, EventId = id };
                _context.Attendees.Add(attendee);
                _context.SaveChanges();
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
