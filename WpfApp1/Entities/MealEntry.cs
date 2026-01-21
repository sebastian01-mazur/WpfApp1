namespace WpfApp1.Entities;

public class MealEntry
{
    public int Id { get; set; }
    public DateTime DateTime { get; set; }

    public string Title { get; set; } = "";

    public List<MealIngredient> Ingredients { get; set; } = new();
}