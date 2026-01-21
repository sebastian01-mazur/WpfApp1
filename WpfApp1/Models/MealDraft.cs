using System;

namespace WpfApp1.Models;

public class MealDraft
{
    public DateTime DateTime { get; set; } = DateTime.Now;
    public string Title { get; set; } = "Posiłek";
    public int Calories { get; set; } = 0;
    public string Details { get; set; } = "";
}