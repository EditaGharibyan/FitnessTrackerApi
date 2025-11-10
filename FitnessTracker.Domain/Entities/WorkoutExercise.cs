using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Domain.Entities
{
    public class WorkoutExercise
    {
        [Key, Column(Order = 0)]
        public int WorkoutId { get; set; }
        [Key, Column(Order = 1)]
        public int ExerciseId { get; set; }
        public int Sets { get; set; }
        public int Reps { get; set; }
        public decimal Weight { get; set; }  
        public Workout Workout { get; set; } = null!;
        public Exercise Exercise { get; set; } = null!;
    }
}
