using Microsoft.Maui.Controls;
using ExercisesApp.ViewModels;


namespace ExercisesApp.Pages;


public partial class Exercise1Page : ContentPage
{
    public Exercise1Page(Exercise1ViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}