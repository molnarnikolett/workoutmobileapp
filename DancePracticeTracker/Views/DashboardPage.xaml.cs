using DancePracticeTracker.Views.State;

namespace DancePracticeTracker.Views;

public partial class DashboardPage : ContentPage
{
    private readonly DashboardState _state;

    public DashboardPage(DashboardState state)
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