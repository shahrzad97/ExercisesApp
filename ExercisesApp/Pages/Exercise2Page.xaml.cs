using Microsoft.Maui.Controls;
using ExercisesApp.ViewModels;

namespace ExercisesApp.Pages;

public partial class Exercise2Page : ContentPage
{
    public Exercise2Page(Exercise2ViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm; // this line connects the page to its ViewModel
    }
}
