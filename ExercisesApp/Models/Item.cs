namespace ExercisesApp.Models;


public class Item
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Today;
    public string ImageUrl { get; set; } = string.Empty; // URL or local path
}