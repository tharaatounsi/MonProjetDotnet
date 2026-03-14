using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace recrutementapp.Models;

public class Application
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public int JobOfferId { get; set; }
    
    [ForeignKey(nameof(JobOfferId))]
    public JobOffer? JobOffer { get; set; }

    [Required]
    public int UserId { get; set; }
    
    [ForeignKey(nameof(UserId))]
    public User? User { get; set; }

    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;

    public string Status { get; set; } = "Pending"; // e.g., Pending, Accepted, Rejected
    
    public string? CoverLetter { get; set; }

    public string? ResumePath { get; set; }

    [NotMapped]
    [Display(Name = "Resume (PDF/Doc)")]
    public IFormFile? ResumeFile { get; set; }

    [Display(Name = "Meeting Link")]
    public string? MeetingLink { get; set; }

    [Display(Name = "Meeting Date")]
    public DateTime? MeetingDate { get; set; }
}
