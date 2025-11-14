using System.Windows.Input;
using Microsoft.Maui.Controls;
using ExercisesApp.Models;
using ExercisesApp.Services;

namespace ExercisesApp.ViewModels;

[QueryProperty(nameof(Item), nameof(Item))]
public class ItemDetailViewModel : BaseViewModel
{
    private readonly ItemRepository _repo;

    public ItemDetailViewModel(ItemRepository repo)
    {
        _repo = repo;
        SaveCommand = new Command(async () => await OnSave());
        CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    private Item _item = new();
    public Item Item
    {
        get => _item;
        set { _item = value; OnPropertyChanged(); }
    }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    private async Task OnSave()
    {
        if (string.IsNullOrWhiteSpace(Item.Title))
        {
            await Application.Current!.MainPage!.DisplayAlert("Validation", "Title is required", "OK");
            return;
        }
        _repo.AddOrUpdate(Item);
        await Shell.Current.GoToAsync("..");
    }
}
