using Assignment1.Data;
using Assignment1.Models;
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment1.Controllers
{
    [Route("events")]
    [Authorize]
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public EventsController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // GET /events
        [AllowAnonymous]
        [HttpGet("")]
        public IActionResult EventManager()
        {
            var events = _context.Events.Include(e => e.Attendees).ToList();
            return View(events);
        }

        // GET /events/details/1
        [HttpGet("details/{id}")]
        public IActionResult Details(int id)
        {
            var ev = _context.Events.Include(e => e.Attendees).FirstOrDefault(e => e.Id == id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        // GET /events/create
        [Authorize(Roles = "Organizer")]
        [HttpGet("create")]
        public IActionResult Create()
        {
            return View();
        }

        // POST /events/create
        [Authorize(Roles = "Organizer")]
        [HttpPost("create")]
        public async Task<IActionResult> Create(Event model, IFormFile? bannerImage)
        {
            if (!string.IsNullOrEmpty(model.Title))
            {
                model.BannerUrl = await UploadBannerAsync(bannerImage);
                _context.Events.Add(model);
                _context.SaveChanges();
                return RedirectToAction("EventManager");
            }
            return View(model);
        }

        // GET /events/edit/1
        [Authorize(Roles = "Organizer")]
        [HttpGet("edit/{id}")]
        public IActionResult Edit(int id)
        {
            var ev = _context.Events.FirstOrDefault(e => e.Id == id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        // POST /events/edit/1
        [Authorize(Roles = "Organizer")]
        [HttpPost("edit/{id}")]
        public async Task<IActionResult> Edit(int id, Event model, IFormFile? bannerImage)
        {
            var ev = _context.Events.FirstOrDefault(e => e.Id == id);
            if (ev == null) return NotFound();

            ev.Title = model.Title;
            ev.Description = model.Description;
            ev.Date = model.Date;
            ev.Location = model.Location;

            if (bannerImage != null)
            {
                ev.BannerUrl = await UploadBannerAsync(bannerImage);
            }

            _context.SaveChanges();
            return RedirectToAction("EventManager");
        }

        // GET /events/delete/1
        [Authorize(Roles = "Organizer")]
        [HttpGet("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var ev = _context.Events.Include(e => e.Attendees).FirstOrDefault(e => e.Id == id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        // POST /events/delete/1
        [Authorize(Roles = "Organizer")]
        [HttpPost("delete/{id}")]
        public IActionResult DeleteConfirmed(int id)
        {
            var ev = _context.Events.Include(e => e.Attendees).FirstOrDefault(e => e.Id == id);
            if (ev == null) return NotFound();
            _context.Events.Remove(ev);
            _context.SaveChanges();
            return RedirectToAction("EventManager");
        }

        // GET /events/1/attendees
        [Authorize(Roles = "Organizer")]
        [HttpGet("{eventId}/attendees")]
        public IActionResult ManageAttendees(int eventId)
        {
            var ev = _context.Events.Include(e => e.Attendees).FirstOrDefault(e => e.Id == eventId);
            if (ev == null) return NotFound();
            ViewData["EventTitle"] = ev.Title;
            return View(ev);
        }

        // POST /events/1/attendees
        [Authorize(Roles = "Organizer")]
        [HttpPost("{eventId}/attendees")]
        public IActionResult ManageAttendees(int eventId, string name, string email)
        {
            var ev = _context.Events.FirstOrDefault(e => e.Id == eventId);
            if (ev == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(email))
            {
                var attendee = new Attendee { Name = name, Email = email, EventId = eventId };
                _context.Attendees.Add(attendee);
                _context.SaveChanges();
            }
            return RedirectToAction("ManageAttendees", new { eventId });
        }

        private async Task<string> UploadBannerAsync(IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return "";

            var connectionString = _configuration["ConnectionStrings:BlobStorage"];
            var containerClient = new BlobContainerClient(connectionString, "event-banners");

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var blobClient = containerClient.GetBlobClient(fileName);

            using var stream = file.OpenReadStream();
            await blobClient.UploadAsync(stream, overwrite: true);

            return blobClient.Uri.ToString();
        }
    }
}