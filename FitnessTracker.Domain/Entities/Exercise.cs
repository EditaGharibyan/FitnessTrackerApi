using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Domain.Entities
{
    public class Exercise
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;  
        public List<WorkoutExercise> WorkoutExercises { get; set; } = new(); 
    }
}
