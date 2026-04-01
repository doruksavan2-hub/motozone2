using Microsoft.AspNetCore.Mvc;
using quızman.Data;
using quızman.Models;
using Microsoft.EntityFrameworkCore;

namespace quızman.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetLeaderboard()
        {
            var scores = await _context.Scores
                .OrderByDescending(s => s.Points)
                .Take(5)
                .Select(s => new { s.Id, s.UserName, s.Points })
                .ToListAsync();
            return Json(scores);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteScore(int id)
        {
            var score = await _context.Scores.FindAsync(id);
            if (score == null) return NotFound();
            
            _context.Scores.Remove(score);
            await _context.SaveChangesAsync();
            return Ok();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
