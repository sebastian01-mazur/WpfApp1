namespace WpfApp1.Models;

public class EntryListItem
{
    public string Time { get; set; } = "";
    public string Kind { get; set; } = "";     // "Posiłek" albo "Trening"
    public string Title { get; set; } = "";    // np. "Obiad" / "Bieganie"
    public int Calories { get; set; }          // kcal + lub -
    public string Details { get; set; } = "";  // np. "Kurczak 200g, ryż 150g" / "30 min"
}