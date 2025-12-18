using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DancePracticeTracker.Model.Models;
using DancePracticeTracker.Model.Services;
using System.Collections.ObjectModel;

namespace DancePracticeTracker.Views.State;

public partial class GalleryState : ObservableObject
{
    private readonly WorkoutService _service;

    public ObservableCollection<Workout> Workouts { get; } = new();

    [ObservableProperty] private Workout? selectedWorkout;

    public GalleryState(WorkoutService service) => _service = service;

    [RelayCommand]
    public async Task LoadAsync()
    {
        var items = await _service.GetWorkoutsWithPhotosAsync();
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