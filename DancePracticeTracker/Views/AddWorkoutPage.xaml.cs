using DancePracticeTracker.Views.State;

namespace DancePracticeTracker.Views;

public partial class AddWorkoutPage : ContentPage
{
    public AddWorkoutPage(AddWorkoutState state)
    {
        InitializeComponent();
        BindingContext = state;
    }
}