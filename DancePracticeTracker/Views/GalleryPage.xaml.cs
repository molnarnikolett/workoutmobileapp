using DancePracticeTracker.Views.State;

namespace DancePracticeTracker.Views;

public partial class GalleryPage : ContentPage
{
    private readonly GalleryState _state;

    public GalleryPage(GalleryState state)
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