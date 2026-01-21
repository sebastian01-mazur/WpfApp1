using System;

namespace WpfApp1.Models;

public class WorkoutDraft
{
    public DateTime DateTime { get; set; } = DateTime.Now;
    public string Title { get; set; } = "Trening";
    public int Minutes { get; set; } = 30;
    public int CaloriesBurned { get; set; } = 0; // będzie ujemne w liście
}