using Microsoft.Maui.Controls;
using ExercisesApp.Pages;


namespace ExercisesApp;


public partial class AppShell : Shell
{
    public AppShell()
    {
        this.InitializeComponent();
        Routing.RegisterRoute(nameof(Pages.ItemDetailPage), typeof(Pages.ItemDetailPage));
    }
}