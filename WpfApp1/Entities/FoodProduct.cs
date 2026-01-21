namespace WpfApp1.Entities;

public class FoodProduct
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    public int KcalPer100g { get; set; }

    // opcjonalnie makro:
    public double ProteinPer100g { get; set; }
    public double FatPer100g { get; set; }
    public double CarbsPer100g { get; set; }
}