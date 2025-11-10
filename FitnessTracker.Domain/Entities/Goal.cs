using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Domain.Entities
{
    public class Goal
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("User")]
        public int UserId { get; set; }
        [Required]
        public string Description { get; set; } = string.Empty;  
        public DateTime TargetDate { get; set; }
        public bool IsAchieved { get; set; } = false;
        public User User { get; set; } = null!;
    }
}
