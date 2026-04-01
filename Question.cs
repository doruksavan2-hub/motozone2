using System.ComponentModel.DataAnnotations;

namespace quızman.Models
{
    public class Question
    {
        public int Id { get; set; }
        
        [Required]
        public string QuestionText { get; set; }
        
        [Required]
        public string OptionA { get; set; }
        
        [Required]
        public string OptionB { get; set; }
        
        [Required]
        public string OptionC { get; set; }
        
        [Required]
        public char CorrectAnswer { get; set; } // 'A', 'B', or 'C'
        
        [Required]
        public string Difficulty { get; set; } // Easy, Normal, Hard
        
        [Required]
        public string Category { get; set; }
    }
}
