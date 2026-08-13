using Assignment1.Data;
using Assignment1.Hubs;
using Assignment1.Models;
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Assignment1.Controllers
{
    [Route("events")]
    [Authorize]
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IHubContext<EventHub> _hubContext;

        public EventsController(ApplicationDbContext context, IConfiguration configuration, IHubContext<EventHub> hubContext)
        {
            _context = context;
            _configuration = configuration;
            _hubContext = hubContext;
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
        [AllowAnonymous]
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
                // Store the Organizer's UserId on the event
                model.OrganizerUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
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

        // POST /events/1/register — self-registration for any logged-in user
        [HttpPost("{eventId}/register")]
        public async Task<IActionResult> Register(int eventId)
        {
            var ev = _context.Events.Include(e => e.Attendees).FirstOrDefault(e => e.Id == eventId);
            if (ev == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userEmail = User.FindFirstValue(ClaimTypes.Email);
            var userName = User.Identity?.Name ?? userEmail;

            // Prevent duplicate registration
            var alreadyRegistered = _context.Attendees.Any(a => a.EventId == eventId && a.UserId == userId);
            if (alreadyRegistered)
            {
                TempData["Error"] = "You are already registered for this event.";
                return RedirectToAction("Details", new { id = eventId });
            }

            var attendee = new Attendee
            {
                Name = userName ?? "Unknown",
                Email = userEmail ?? "Unknown",
                EventId = eventId,
                UserId = userId
            };

            _context.Attendees.Add(attendee);
            _context.SaveChanges();

            // Reload attendees for accurate count
            var attendeeCount = _context.Attendees.Count(a => a.EventId == eventId);

            // Broadcast to all clients viewing this event
            await _hubContext.Clients.Group($"event-{eventId}")
                .SendAsync("AttendeeRegistered", attendeeCount, attendee.Name, attendee.Email);

            // Send private notification to the Organizer
            if (!string.IsNullOrEmpty(ev.OrganizerUserId))
            {
                await _hubContext.Clients.User(ev.OrganizerUserId)
                    .SendAsync("OrganizerNotification", $"{userEmail} just registered for your {ev.Title}.");
            }

            return RedirectToAction("Details", new { id = eventId });
        }

        // POST /events/1/unregister — self-unregister for any logged-in user
        [HttpPost("{eventId}/unregister")]
        public async Task<IActionResult> Unregister(int eventId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var attendee = _context.Attendees.FirstOrDefault(a => a.EventId == eventId && a.UserId == userId);
            if (attendee == null)
            {
                TempData["Error"] = "You are not registered for this event.";
                return RedirectToAction("Details", new { id = eventId });
            }

            _context.Attendees.Remove(attendee);
            _context.SaveChanges();

            var attendeeCount = _context.Attendees.Count(a => a.EventId == eventId);

            // Broadcast updated count and name to all clients viewing this event
            await _hubContext.Clients.Group($"event-{eventId}")
                .SendAsync("AttendeeUnregistered", attendeeCount, attendee.Name);

            return RedirectToAction("Details", new { id = eventId });
        }

        // POST /events/1/attendees/2/remove
        [Authorize(Roles = "Organizer")]
        [HttpPost("{eventId}/attendees/{attendeeId}/remove")]
        public IActionResult RemoveAttendee(int eventId, int attendeeId)
        {
            var attendee = _context.Attendees.FirstOrDefault(a => a.Id == attendeeId && a.EventId == eventId);
            if (attendee == null) return NotFound();

            _context.Attendees.Remove(attendee);
            _context.SaveChanges();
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