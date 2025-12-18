using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DancePracticeTracker.Model.Models;
using DancePracticeTracker.Model.Services;
using System.Collections.ObjectModel;

namespace DancePracticeTracker.Views.State;

public partial class WorkoutListState : ObservableObject
{
    private readonly WorkoutService _service;

    [ObservableProperty] private Workout? selectedWorkout;
    public ObservableCollection<Workout> Workouts { get; } = new();

    public WorkoutListState(WorkoutService service) => _service = service;

    [RelayCommand]
    public async Task LoadAsync()
    {
        var items = await _service.GetAllAsync();
        Workouts.Clear();
        foreach (var w in items) Workouts.Add(w);
    }

    partial void OnSelectedWorkoutChanged(Workout? value)
    {
        if (value is null) return;

        OpenDetailsCommand.Execute(value.Id);

        SelectedWorkout = null;
    }

    [RelayCommand]
    private async Task OpenDetailsAsync(int workoutId)
    {
        await Shell.Current.GoToAsync($"workoutdetails?id={workoutId}");
    }
}
