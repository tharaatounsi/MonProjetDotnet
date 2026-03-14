using System.ComponentModel.DataAnnotations;

namespace recrutementapp.Models;

public class User
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    public string Role { get; set; } = "Candidate"; // e.g., Admin, Recruiter, Candidate
    
    // Navigation properties
    public ICollection<Application> Applications { get; set; } = new List<Application>();
}
