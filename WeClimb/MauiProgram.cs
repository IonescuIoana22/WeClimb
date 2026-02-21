using Microsoft.Extensions.Logging;
using WeClimb.Views; // Add this namespace for your views
using WeClimb.Services; // Add this for your services (we'll create an auth service)

namespace WeClimb;

public static class  MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        // Create a new MauiApp builder
        // This is the entry point for your MAUI application
        // It allows you to configure services, fonts, and other app settings
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Register pages
        builder.Services.AddTransient<LoginPage>();
        
        // Register services
        builder.Services.AddSingleton<IAuthService, AuthService>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // 🔥 Register your FirebaseService for dependency injection
        builder.Services.AddSingleton<FirebaseService>();
        builder.Services.AddSingleton<UserService>();

        return builder.Build();
    }
}
