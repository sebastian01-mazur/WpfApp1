namespace WpfApp1.Entities;

public class WorkoutEntry
{
    public int Id { get; set; }
    public DateTime DateTime { get; set; }

    public int WorkoutTypeId { get; set; }
    public WorkoutType WorkoutType { get; set; } = null!;

    public int Minutes { get; set; }
}