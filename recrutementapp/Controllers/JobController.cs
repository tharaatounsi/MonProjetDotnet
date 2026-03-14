using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using recrutementapp.Data;
using recrutementapp.Models;

namespace recrutementapp.Controllers;

public class JobController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly recrutementapp.Services.IEmailSender _emailSender;
    private readonly IWebHostEnvironment _webHostEnvironment;

    public JobController(ApplicationDbContext context, recrutementapp.Services.IEmailSender emailSender, IWebHostEnvironment webHostEnvironment)
    {
        _context = context;
        _emailSender = emailSender;
        _webHostEnvironment = webHostEnvironment;
    }

    // GET: Job
    public async Task<IActionResult> Index()
    {
        return View(await _context.JobOffers.ToListAsync());
    }

    // GET: Job/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var jobOffer = await _context.JobOffers
            .Include(j => j.Applications)
            .FirstOrDefaultAsync(m => m.Id == id);
            
        if (jobOffer == null)
            return NotFound();

        return View(jobOffer);
    }

    // GET: Job/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Job/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Title,Description,Company,Location")] JobOffer jobOffer)
    {
        if (ModelState.IsValid)
        {
            jobOffer.CreatedAt = DateTime.UtcNow;
            _context.Add(jobOffer);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(jobOffer);
    }

    // GET: Job/Apply/5
    [Authorize]
    public async Task<IActionResult> Apply(int? id)
    {
        if (id == null)
            return NotFound();

        var jobOffer = await _context.JobOffers.FindAsync(id);
        if (jobOffer == null)
            return NotFound();

        ViewBag.JobTitle = jobOffer.Title;
        // User is guaranteed to be logged in due to [Authorize]
        return View(new Application { JobOfferId = jobOffer.Id });
    }

    // POST: Job/Apply
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Apply([Bind("JobOfferId,CoverLetter,ResumeFile")] Application application)
    {
        var jobOffer = await _context.JobOffers.FindAsync(application.JobOfferId);
        if (jobOffer == null) return NotFound();

        if (ModelState.IsValid)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
            {
                return Unauthorized();
            }

            application.UserId = userId;
            application.AppliedAt = DateTime.UtcNow;
            application.Status = "Pending";
            
            if (application.ResumeFile != null)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "resumes");
                Directory.CreateDirectory(uploadsFolder); // Ensures the directory exists
                
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + application.ResumeFile.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await application.ResumeFile.CopyToAsync(fileStream);
                }
                
                application.ResumePath = "uploads/resumes/" + uniqueFileName;
            }

            _context.Add(application);
            await _context.SaveChangesAsync();

            // Send confirmation email to the candidate
            var userEmail = User.FindFirstValue(ClaimTypes.Email);
            var userName = User.Identity?.Name ?? "Candidate";
            
            if (!string.IsNullOrEmpty(userEmail))
            {
                string subject = $"Application Confirmation: {jobOffer.Title}";
                string message = $"Hello {userName},<br><br>This email confirms that your application for the position of <b>{jobOffer.Title}</b> at <b>{jobOffer.Company}</b> has been successfully received.<br><br>Our recruitment team will review your profile shortly.<br><br>Best regards,<br>The Recruitment Team";
                
                await _emailSender.SendEmailAsync(userEmail, subject, message);
            }

            return RedirectToAction(nameof(Index));
        }
        
        ViewBag.JobTitle = jobOffer.Title;
        return View(application);
    }
}
