
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DancePracticeTracker.Model.Models;
using DancePracticeTracker.Model.Services;
using System.Collections.ObjectModel;


namespace DancePracticeTracker.Views.State;

public partial class AddWorkoutState : ObservableObject
{
    private readonly WorkoutService _service;

    [ObservableProperty] private string name = "";
    [ObservableProperty] private int durationMinutes = 0;
    [ObservableProperty] private string difficulty = "Easy";
    [ObservableProperty] private string notes = "";
    [ObservableProperty] private DateTime date = DateTime.Today;
    [ObservableProperty] private string? imagePath;

    public AddWorkoutState(WorkoutService service) => _service = service;
    public ObservableCollection<string> Difficulties { get; } =
    new() { "Easy", "Medium", "Hard" };

    [RelayCommand]
    private async Task TakePhotoAsync()
    {
        try
        {
            if (!MediaPicker.Default.IsCaptureSupported)
            {
                await Shell.Current.DisplayAlert("Hiba", "A kamera nem támogatott ezen az eszközön.", "OK");
                return;
            }

            var photo = await MediaPicker.Default.CapturePhotoAsync();
            if (photo is null) return;

            ImagePath = await SaveFileToAppDataAsync(photo);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Hiba", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task PickPhotoAsync()
    {
        try
        {
            var photo = await MediaPicker.Default.PickPhotoAsync();
            if (photo is null) return;

            ImagePath = await SaveFileToAppDataAsync(photo);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Hiba", ex.Message, "OK");
        }
    }


    [RelayCommand]
    private async Task SaveAsync()
    {
        try
        {
            await _service.AddWorkoutAsync(new Workout
            {
                Name = Name,
                DurationMinutes = DurationMinutes,
                Difficulty = Difficulty,
                Notes = Notes,
                Date = Date,
                ImagePath = ImagePath
            });

            Name = "";
            Notes = "";
            DurationMinutes = 0;
            Difficulty = "Easy";
            Date = DateTime.Today;
            ImagePath = null;

            await Shell.Current.DisplayAlert("Mentve", "Edzés elmentve.", "OK");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Hiba", ex.Message, "OK");
        }
    }
    private static async Task<string> SaveFileToAppDataAsync(FileResult photo)
    {
        var destDir = Path.Combine(FileSystem.AppDataDirectory, "workout_photos");
        Directory.CreateDirectory(destDir);

        var ext = Path.GetExtension(photo.FileName);
        if (string.IsNullOrWhiteSpace(ext)) ext = ".jpg";

        var fileName = $"{DateTime.Now:yyyyMMdd_HHmmss}{ext}";
        var destPath = Path.Combine(destDir, fileName);

        await using var srcStream = await photo.OpenReadAsync();
        await using var destStream = File.OpenWrite(destPath);
        await srcStream.CopyToAsync(destStream);

        return destPath;
    }
}