using DancePracticeTracker.Model.Data;
using DancePracticeTracker.Model.Models;

namespace DancePracticeTracker.Model.Services;

public class WorkoutService
{
    private readonly IWorkoutRepository _repo;

    public WorkoutService(IWorkoutRepository repo)
    {
        _repo = repo;
    }

    public async Task AddWorkoutAsync(Workout workout)
    {
        if (string.IsNullOrWhiteSpace(workout.Name))
            throw new ArgumentException("Az edzés neve kötelező.");

        if (workout.DurationMinutes <= 0)
            throw new ArgumentException("Az időtartam legyen pozitív perc.");

        if (workout.Date == default)
            workout.Date = DateTime.Today;

        await _repo.AddAsync(workout);
    }

    public Task<Workout?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

    public async Task UpdateWorkoutAsync(Workout workout)
    {
        if (workout.Id <= 0)
            throw new ArgumentException("Érvénytelen edzés azonosító.");

        if (string.IsNullOrWhiteSpace(workout.Name))
            throw new ArgumentException("Az edzés neve kötelező.");

        if (workout.DurationMinutes <= 0)
            throw new ArgumentException("Az időtartam legyen pozitív perc.");

        await _repo.UpdateAsync(workout);
    }

    public async Task<DashboardStats> GetDashboardStatsAsync()
    {
        var all = await _repo.GetAllAsync();

        var totalWorkouts = all.Count;
        var totalMinutes = all.Sum(w => w.DurationMinutes);
        var lastDate = all.Count == 0 ? (DateTime?)null : all.Max(w => w.Date);

        return new DashboardStats
        {
            TotalWorkouts = totalWorkouts,
            TotalMinutes = totalMinutes,
            LastWorkoutDate = lastDate
        };
    }

    public Task<IReadOnlyList<Workout>> GetAllAsync()
        => _repo.GetAllAsync();
    public async Task<IReadOnlyList<Workout>> GetWorkoutsWithPhotosAsync()
    {
        var all = await _repo.GetAllAsync();
        return all.Where(w => !string.IsNullOrWhiteSpace(w.ImagePath)).ToList();
    }
}
