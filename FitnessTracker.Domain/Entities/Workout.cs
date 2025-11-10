using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Domain.Entities
{
    public class Workout
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("User")]
        public int UserId { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        [Required]
        public string Type { get; set; } = string.Empty;  
        public List<WorkoutExercise> WorkoutExercises { get; set; } = new();  
        public User? User { get; set; }
    }
}
