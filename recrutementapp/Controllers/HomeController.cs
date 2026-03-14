using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using recrutementapp.Data;
using recrutementapp.Models;

namespace recrutementapp.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var latestJobs = await _context.JobOffers
            .OrderByDescending(j => j.CreatedAt)
            .Take(6)
            .ToListAsync();
        return View(latestJobs);
    }
    
    public IActionResult Privacy()
    {
        return View();
    }
}
