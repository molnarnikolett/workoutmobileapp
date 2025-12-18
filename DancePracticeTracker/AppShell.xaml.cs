using DancePracticeTracker.Views;

namespace DancePracticeTracker
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("workoutdetails", typeof(WorkoutDetailsPage));
        }
    }
}
