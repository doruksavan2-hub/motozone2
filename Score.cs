using System.ComponentModel.DataAnnotations;

namespace quızman.Models
{
    public class Score
    {
        public int Id { get; set; }
        
        [Required]
        public string UserName { get; set; }
        
        [Required]
        public int Points { get; set; }
        
        [Required]
        public int CorrectCount { get; set; }
        
        [Required]
        public int WrongCount { get; set; }
        
        [Required]
        public string Difficulty { get; set; }
        
        public DateTime Date { get; set; } = DateTime.Now;
    }
}
