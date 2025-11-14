using System.Collections.ObjectModel;
using System.Text.Json;
using ExercisesApp.Models;
using Microsoft.Maui.Storage;

namespace ExercisesApp.Services;

public class ItemRepository  
{
    private const string Key = "items_store_v1";

    public ObservableCollection<Item> Items { get; } = new();

    public void Load()
    {
        Items.Clear();
        var json = Preferences.Get(Key, string.Empty);
        if (!string.IsNullOrWhiteSpace(json))
        {
            var list = JsonSerializer.Deserialize<List<Item>>(json) ?? new();
            foreach (var it in list.OrderByDescending(i => i.Date))
                Items.Add(it);
        }
        else
        {
            // Seed 5 demo items
            var seed = new List<Item>
            {
                new() { Title="Meeting Notes", Description="Project kickoff with team.", Date=DateTime.Today.AddDays(-2), ImageUrl="https://picsum.photos/seed/1/200/140" },
                new() { Title="Grocery List", Description="Milk, Eggs, Coffee, Pasta.", Date=DateTime.Today.AddDays(-1), ImageUrl="https://picsum.photos/seed/2/200/140" },
                new() { Title="Workout Plan", Description="Leg day routine.", Date=DateTime.Today, ImageUrl="https://picsum.photos/seed/3/200/140" },
                new() { Title="Reading", Description="Finish chapter 5.", Date=DateTime.Today.AddDays(1), ImageUrl="https://picsum.photos/seed/4/200/140" },
                new() { Title="Travel", Description="Book train tickets to Verona.", Date=DateTime.Today.AddDays(2), ImageUrl="https://picsum.photos/seed/5/200/140" },
            };
            foreach (var it in seed.OrderByDescending(i => i.Date))
                Items.Add(it);
            Save();
        }
    }

    public void Save()
    {
        var list = Items.ToList();
        var json = JsonSerializer.Serialize(list);
        Preferences.Set(Key, json);
    }

    public void AddOrUpdate(Item item)
    {
        var existing = Items.FirstOrDefault(x => x.Id == item.Id);
        if (existing is null)
        {
            Items.Insert(0, item);
        }
        else
        {
            var idx = Items.IndexOf(existing);
            Items[idx] = item;
        }
        Save();
    }

    public void Delete(Item item)
    {
        if (Items.Remove(item))
            Save();
    }
}