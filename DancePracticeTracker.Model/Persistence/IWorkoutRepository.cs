using DancePracticeTracker.Model.Models;

namespace DancePracticeTracker.Model.Data;

public interface IWorkoutRepository
{
    Task InitializeAsync();
    Task AddAsync(Workout workout);
    Task<IReadOnlyList<Workout>> GetAllAsync();

    Task<Workout?> GetByIdAsync(int id);
    Task UpdateAsync(Workout workout);
}