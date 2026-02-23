using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;  // For async LINQ
using MovieApp.Data;
using MovieApp.Models.Entities;
using MovieApp.Services;  // For IEmailSender
using MovieApp.Models.ViewModels;  // ← ADD THIS

namespace MovieApp.Controllers
{
    public class ContactController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ContactController> _logger;
        private readonly IEmailSender _emailSender;

        public ContactController(
            AppDbContext context,
            ILogger<ContactController> logger,
            IEmailSender emailSender)
        {
            _context = context;
            _logger = logger;
            _emailSender = emailSender;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> SendMessage(ContactFormModel model)
        {
            if (!ModelState.IsValid)
                return View("Index", model);

            var contactMessage = new ContactMessage
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                Subject = model.Subject,
                Message = model.Message,
                SentDate = DateTime.UtcNow,
                IsRead = false
            };

            _context.ContactMessages.Add(contactMessage);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Your message has been sent! We'll respond within 24 hours.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Subscribe(string email)
        {
            if (string.IsNullOrEmpty(email) || !email.Contains("@"))
                return Json(new { success = false, message = "Invalid email" });

            var exists = await _context.NewsletterSubscribers
                .AnyAsync(s => s.Email == email);

            if (!exists)
            {
                _context.NewsletterSubscribers.Add(new NewsletterSubscriber
                {
                    Email = email,
                    SubscribedDate = DateTime.UtcNow,
                    IsActive = true
                });
                await _context.SaveChangesAsync();
            }

            return Json(new { success = true, message = "Subscribed successfully!" });
        }
    }
}