namespace DancePracticeTracker.Model.Models;

public class Workout
{
    public int Id { get; set; }

    public DateTime Date { get; set; } = DateTime.Today;

    public string Name { get; set; } = "";
    public int DurationMinutes { get; set; } = 0;
    public string Difficulty { get; set; } = "Easy";

    public string Notes { get; set; } = "";
    public string? ImagePath { get; set; }
}
