using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DancePracticeTracker.Model.Services;

namespace DancePracticeTracker.Views.State;

public partial class DashboardState : ObservableObject
{
    private readonly WorkoutService _service;

    [ObservableProperty] private int totalWorkouts;
    [ObservableProperty] private int totalMinutes;
    [ObservableProperty] private DateTime? lastWorkoutDate;

    public DashboardState(WorkoutService service) => _service = service;

    [RelayCommand]
    public async Task LoadAsync()
    {
        var stats = await _service.GetDashboardStatsAsync();
        TotalWorkouts = stats.TotalWorkouts;
        TotalMinutes = stats.TotalMinutes;
        LastWorkoutDate = stats.LastWorkoutDate;
    }
}
