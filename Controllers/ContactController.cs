using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using NeooreWebsite.Services;
using NeooreWebsite.ViewModels;

namespace NeooreWebsite.Controllers
{
    public class ContactController : Controller
    {
        private readonly IEmailService _emailService;
        private readonly ILogger<ContactController> _logger;

        public ContactController(IEmailService emailService, ILogger<ContactController> logger)
        {
            _emailService = emailService;
            _logger = logger;
        }

        // GET: /contact
        [HttpGet]
        public IActionResult Index()
        {
            ViewData["Title"] = "Contact Us";
            ViewData["Description"] = "Contact Neoore Training Solutions in Musina, Limpopo. WhatsApp, email or send us an enquiry about training for your team.";
            return View(new ContactViewModel());
        }

        // POST: /contact
        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("contact-form")]
        public async Task<IActionResult> Index(ContactViewModel model)
        {
            ViewData["Title"] = "Contact Us";
            ViewData["Description"] = "Contact Neoore Training Solutions in Musina, Limpopo.";

            // Honeypot: if filled, silently reject (pretend success so bots don't retry)
            if (!string.IsNullOrWhiteSpace(model.Website))
            {
                _logger.LogWarning("Honeypot triggered from IP {IP}.", HttpContext.Connection.RemoteIpAddress);
                TempData["ContactSuccess"] = "Thank you. Your message has been received.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                TempData["ContactError"] = "Please check the form and try again.";
                return View(model);
            }

            var sent = await _emailService.SendContactEnquiryAsync(model);

            if (sent)
            {
                TempData["ContactSuccess"] = $"Thank you, {model.Name}. Your enquiry has been received — we will get back to you shortly.";
                return RedirectToAction(nameof(Index));
            }

            // Email failed. Keep the user's data so they don't retype it, and show a fallback message.
            TempData["ContactError"] = "Sorry, we could not send your enquiry right now. Please try again, or contact us directly on WhatsApp or email.";
            return View(model);
        }
    }
}