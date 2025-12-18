using Microsoft.Extensions.Logging;
using DancePracticeTracker.Model.Data;
using DancePracticeTracker.Model.Persistence;
using DancePracticeTracker.Model.Services;
using DancePracticeTracker.Views;
using DancePracticeTracker.Views.State;

namespace DancePracticeTracker
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            // App + Shell
            builder.Services.AddSingleton<App>();
            builder.Services.AddSingleton<AppShell>();

            // Database path
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "dance_practice.db3");

            // Model layer
            builder.Services.AddSingleton<IWorkoutRepository>(_ => new SqliteWorkoutRepository(dbPath));
            builder.Services.AddSingleton<WorkoutService>();

            // View state
            builder.Services.AddTransient<AddWorkoutState>();
            builder.Services.AddTransient<WorkoutListState>();
            builder.Services.AddTransient<DashboardState>();
            builder.Services.AddTransient<WorkoutDetailsState>();
            builder.Services.AddTransient<GalleryState>();

            // Views
            builder.Services.AddTransient<AddWorkoutPage>();
            builder.Services.AddTransient<WorkoutListPage>();
            builder.Services.AddTransient<DashboardPage>();
            builder.Services.AddTransient<WorkoutDetailsPage>();
            builder.Services.AddTransient<GalleryPage>();

            return builder.Build();
        }
    }
}
