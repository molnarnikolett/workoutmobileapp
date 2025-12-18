using DancePracticeTracker.Views.State;

namespace DancePracticeTracker.Views;

public partial class WorkoutListPage : ContentPage
{
    private readonly WorkoutListState _state;

    public WorkoutListPage(WorkoutListState state)
    {
        InitializeComponent();
        BindingContext = _state = state;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _state.LoadAsync();
    }
}