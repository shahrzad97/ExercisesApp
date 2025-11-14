using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using ExercisesApp.Models;
using ExercisesApp.Services;

namespace ExercisesApp.ViewModels;

public class Exercise2ViewModel : BaseViewModel
{
    private readonly ItemRepository _repo;

    public Exercise2ViewModel(ItemRepository repo)
    {
        _repo = repo;

        AddCommand = new Command(async () => await OnAdd());
        DeleteCommand = new Command<Item>(OnDelete);
        RefreshCommand = new Command(OnRefresh);
        EditCommand = new Command<Item>(async item => await Edit(item)); 

        _repo.Load();
    }

    public ObservableCollection<Item> Items => _repo.Items;

    public ICommand AddCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand RefreshCommand { get; }
    public ICommand EditCommand { get; } // expose as ICommand

    private async Task OnAdd()
    {
        var newItem = new Item();
        var navParams = new Dictionary<string, object> { { "Item", newItem } };
        await Shell.Current.GoToAsync(nameof(Pages.ItemDetailPage), navParams);
    }

    private void OnDelete(Item? item)
    {
        if (item is null) return;
        _repo.Delete(item);
    }

    private void OnRefresh() => _repo.Load();

    private async Task Edit(Item item) // kept as a method the command calls
    {
        var navParams = new Dictionary<string, object> { { "Item", item } };
        await Shell.Current.GoToAsync(nameof(Pages.ItemDetailPage), navParams);
    }
}
