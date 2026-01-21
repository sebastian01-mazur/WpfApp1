using Microsoft.EntityFrameworkCore;
using System.IO;
using WpfApp1.Entities;

namespace WpfApp1.Data;

public class AppDbContext : DbContext
{
    public DbSet<FoodProduct> FoodProducts => Set<FoodProduct>();
    public DbSet<MealEntry> MealEntries => Set<MealEntry>();
    public DbSet<MealIngredient> MealIngredients => Set<MealIngredient>();
    public DbSet<WorkoutType> WorkoutTypes => Set<WorkoutType>();
    public DbSet<WorkoutEntry> WorkoutEntries => Set<WorkoutEntry>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var dbPath = Path.Combine(AppContext.BaseDirectory, "WpfApp1.db");
        optionsBuilder.UseSqlite($"Data Source={dbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FoodProduct>()
            .HasIndex(p => p.Name)
            .IsUnique();

        modelBuilder.Entity<MealIngredient>()
            .HasOne(i => i.MealEntry)
            .WithMany(m => m.Ingredients)
            .HasForeignKey(i => i.MealEntryId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MealIngredient>()
            .HasOne(i => i.FoodProduct)
            .WithMany()
            .HasForeignKey(i => i.FoodProductId);

        // Seed (żebyś od razu miał produkty i typy treningu)
        modelBuilder.Entity<FoodProduct>().HasData(
            new FoodProduct { Id = 1, Name = "Ryż (suchy)", KcalPer100g = 360, ProteinPer100g = 7.0, FatPer100g = 0.7, CarbsPer100g = 80.0 },
            new FoodProduct { Id = 2, Name = "Pierś z kurczaka", KcalPer100g = 120, ProteinPer100g = 23.0, FatPer100g = 2.0, CarbsPer100g = 0.0 },
            new FoodProduct { Id = 3, Name = "Owsianka", KcalPer100g = 380, ProteinPer100g = 13.0, FatPer100g = 7.0, CarbsPer100g = 67.0 }
        );

        modelBuilder.Entity<WorkoutType>().HasData(
            new WorkoutType { Id = 1, Name = "Bieganie", KcalPerMinute = 10 },
            new WorkoutType { Id = 2, Name = "Rower", KcalPerMinute = 8 },
            new WorkoutType { Id = 3, Name = "Siłownia", KcalPerMinute = 7 }
        );
    }
}