using DancePracticeTracker.Views.State;

namespace DancePracticeTracker.Views;

[QueryProperty(nameof(WorkoutId), "id")]
public partial class WorkoutDetailsPage : ContentPage
{
    private readonly WorkoutDetailsState _state;
    private int _workoutId;

    public string WorkoutId
    {
        set
        {
            _workoutId = int.TryParse(value, out var id) ? id : 0;
        }
    }

    public WorkoutDetailsPage(WorkoutDetailsState state)
    {
        InitializeComponent();
        BindingContext = _state = state;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_workoutId > 0)
            await _state.LoadAsync(_workoutId);
    }
}