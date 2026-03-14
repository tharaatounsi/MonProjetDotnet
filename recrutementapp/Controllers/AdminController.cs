using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using recrutementapp.Data;
using recrutementapp.Models;

namespace recrutementapp.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly recrutementapp.Services.IEmailSender _emailSender;

    public AdminController(ApplicationDbContext context, recrutementapp.Services.IEmailSender emailSender)
    {
        _context = context;
        _emailSender = emailSender;
    }

    // GET: Admin
    public async Task<IActionResult> Index()
    {
        ViewBag.TotalJobs = await _context.JobOffers.CountAsync();
        ViewBag.TotalApplications = await _context.Applications.CountAsync();
        ViewBag.TotalUsers = await _context.Users.CountAsync();
        
        return View();
    }

    // GET: Admin/JobOffers
    public async Task<IActionResult> JobOffers()
    {
        var jobOffers = await _context.JobOffers.OrderByDescending(j => j.CreatedAt).ToListAsync();
        return View(jobOffers);
    }

    // GET: Admin/Applications
    public async Task<IActionResult> Applications()
    {
        var applications = await _context.Applications
            .Include(a => a.JobOffer)
            .Include(a => a.User)
            .OrderByDescending(a => a.AppliedAt)
            .ToListAsync();
            
        return View(applications);
    }

    // POST: Admin/UpdateApplicationStatus
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateApplicationStatus(int id, string status, string? meetingLink, DateTime? meetingDate)
    {
        var application = await _context.Applications
            .Include(a => a.User)
            .Include(a => a.JobOffer)
            .FirstOrDefaultAsync(a => a.Id == id);
            
        if (application != null)
        {
            application.Status = status;
            
            if (status == "Accepted")
            {
                application.MeetingLink = meetingLink;
                application.MeetingDate = meetingDate;
            }

            await _context.SaveChangesAsync();

            // Send notification email to the candidate
            if (application.User != null && application.JobOffer != null)
            {
                string subject = $"Application Status Update: {application.JobOffer.Title}";
                string message = "";

                if (status == "Accepted") 
                {
                    message = $"Congratulations {application.User.Name}! Your application for {application.JobOffer.Title} has been accepted.<br><br>";
                    
                    if (!string.IsNullOrEmpty(meetingLink) && meetingDate.HasValue)
                    {
                        message += $"We would like to invite you to an online interview.<br>";
                        message += $"<b>Date & Time:</b> {meetingDate.Value.ToString("MMM dd, yyyy HH:mm")}<br>";
                        message += $"<b>Meeting Link:</b> <a href=\"{meetingLink}\">{meetingLink}</a><br><br>";
                    }
                    
                    message += "We will contact you shortly with further steps.";
                }
                else
                {
                    message = $"Dear {application.User.Name}, thank you for applying to {application.JobOffer.Title}. Unfortunately, we have decided not to move forward with your application at this time.";
                }

                await _emailSender.SendEmailAsync(application.User.Email, subject, message);
            }
        }
        
        return RedirectToAction(nameof(Applications));
    }
}
