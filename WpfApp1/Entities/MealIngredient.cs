namespace WpfApp1.Entities;

public class MealIngredient
{
    public int Id { get; set; }

    public int MealEntryId { get; set; }
    public MealEntry MealEntry { get; set; } = null!;
     
    public int FoodProductId { get; set; }
    public FoodProduct FoodProduct { get; set; } = null!;

    public double Grams { get; set; }
}