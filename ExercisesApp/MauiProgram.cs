using Microsoft.Maui;
using Microsoft.Maui.Hosting;
using ExercisesApp.Services;
using ExercisesApp.ViewModels;
using ExercisesApp.Pages;      



namespace ExercisesApp;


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


        // DI registrations
        
        // Services
        builder.Services.AddSingleton<ItemRepository>();

        // ViewModels
        builder.Services.AddTransient<Exercise1ViewModel>();
        builder.Services.AddTransient<Exercise2ViewModel>();
        builder.Services.AddTransient<Exercise3ViewModel>();
        builder.Services.AddTransient<ItemDetailViewModel>();

        // Pages
        builder.Services.AddTransient<Exercise1Page>();
        builder.Services.AddTransient<Exercise2Page>();     
        builder.Services.AddTransient<ItemDetailPage>();
        builder.Services.AddTransient<Exercise3Page>();     



        return builder.Build();
    }
}