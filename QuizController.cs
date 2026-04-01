using Microsoft.AspNetCore.Mvc;
using quızman.Data;
using quızman.Models;
using Microsoft.EntityFrameworkCore;

namespace quızman.Controllers
{
    public class QuizController : Controller
    {
        private readonly AppDbContext _context;

        public QuizController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Game(string name, string difficulty)
        {
            if (string.IsNullOrEmpty(name)) return RedirectToAction("Index", "Home");

            var questions = await _context.Questions
                .Where(q => q.Difficulty == difficulty)
                .OrderBy(q => Guid.NewGuid()) // Random
                .ToListAsync();

            ViewBag.UserName = name;
            ViewBag.Difficulty = difficulty;
            
            // Zaman ayarı
            ViewBag.TimePerQuestion = difficulty switch
            {
                "Kolay" => 30,
                "Normal" => 15,
                "Zor" => 10,
                _ => 15
            };

            return View(questions);
        }

        [HttpPost]
        public async Task<IActionResult> SaveScore([FromBody] Score score)
        {
            if (score == null) return BadRequest();
            
            _context.Scores.Add(score);
            await _context.SaveChangesAsync();
            return Ok();
        }

        public IActionResult Result(string name, int correct, int wrong, int points, string difficulty)
        {
            ViewBag.UserName = name;
            ViewBag.Correct = correct;
            ViewBag.Wrong = wrong;
            ViewBag.Points = points;
            ViewBag.Difficulty = difficulty;

            // Rütbe Belirleme
            string rank = "";
            string emoji = "";
            int total = correct + wrong;

            if (correct == total && total > 0)
            {
                rank = "BİLGİN";
                emoji = "🧙‍♂️";
            }
            else if (correct >= 20)
            {
                rank = "ZEKİ";
                emoji = "🧠";
            }
            else if (correct >= 10)
            {
                rank = "TECRÜBELİ";
                emoji = "👨‍🎓";
            }
            else
            {
                rank = "APTAL";
                emoji = "🤡";
            }

            ViewBag.Rank = rank;
            ViewBag.Emoji = emoji;

            return View();
        }
    }
}
