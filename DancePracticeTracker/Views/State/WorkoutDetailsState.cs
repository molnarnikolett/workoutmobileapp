using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DancePracticeTracker.Model.Models;
using DancePracticeTracker.Model.Services;

namespace DancePracticeTracker.Views.State;

public partial class WorkoutDetailsState : ObservableObject
{
    private readonly WorkoutService _service;

    [ObservableProperty] private Workout? workout;

    public WorkoutDetailsState(WorkoutService service) => _service = service;

    [RelayCommand]
    public async Task LoadAsync(int id)
    {
        Workout = await _service.GetByIdAsync(id);
    }
}