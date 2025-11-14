using Microsoft.Maui.Controls;
using ExercisesApp.ViewModels;

namespace ExercisesApp.Pages;

public partial class ItemDetailPage : ContentPage
{
    public ItemDetailPage(ItemDetailViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
