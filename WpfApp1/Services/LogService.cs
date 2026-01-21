using Microsoft.EntityFrameworkCore;
using WpfApp1.Data;
using WpfApp1.Entities;
using WpfApp1.Models;

namespace WpfApp1.Services;

public class LogService
{
    public async Task<List<EntryListItem>> GetEntriesForDayAsync(DateTime day, CancellationToken ct)
    {
        var date = day.Date;
        var next = date.AddDays(1);

        await using var db = new AppDbContext();

        var meals = await db.MealEntries
            .AsNoTracking()
            .Include(m => m.Ingredients)
                .ThenInclude(i => i.FoodProduct)
            .Where(m => m.DateTime >= date && m.DateTime < next)
            .ToListAsync(ct);

        var workouts = await db.WorkoutEntries
            .AsNoTracking()
            .Include(w => w.WorkoutType)
            .Where(w => w.DateTime >= date && w.DateTime < next)
            .ToListAsync(ct);

        var items = new List<EntryListItem>();

        foreach (var m in meals)
        {
            var kcal = CalculateMealCalories(m);
            var details = string.Join(", ",
                m.Ingredients.Select(i => $"{i.FoodProduct.Name} {i.Grams:0}g"));

            items.Add(new EntryListItem
            {
                Time = m.DateTime.ToString("HH:mm"),
                Kind = "Posiłek",
                Title = m.Title,
                Calories = (int)Math.Round(kcal),
                Details = details
            });
        }

        foreach (var w in workouts)
        {
            var kcal = w.Minutes * w.WorkoutType.KcalPerMinute;

            items.Add(new EntryListItem
            {
                Time = w.DateTime.ToString("HH:mm"),
                Kind = "Trening",
                Title = w.WorkoutType.Name,
                Calories = -Math.Abs(kcal),
                Details = $"{w.Minutes} min"
            });
        }

        return items.OrderBy(i => i.Time).ToList();
    }

    public async Task AddMealDraftAsync(MealDraft draft, CancellationToken ct)
    {
        await using var db = new AppDbContext();

        // Na razie traktujemy draft.Details jako tekst, bez składników.
        // Składniki dołożymy w kolejnym kroku (D+), gdy zrobimy wybór produktów i gramaturę.
        var meal = new MealEntry
        {
            DateTime = draft.DateTime,
            Title = draft.Title,
            Ingredients = new List<MealIngredient>()
        };

        // Minimalnie: zapisz "kalorie z ręki" jako jeden pseudo-składnik? (nie róbmy tego)
        // Zostawimy bez składników i pokażemy kcal jako 0; albo dodajemy placeholder.
        // Żeby jednak była zgodność z listą: dodamy 1 składnik "Owsianka" o gramach wyliczonych z kcal (demo).
        if (draft.Calories > 0)
        {
            var product = await db.FoodProducts.FirstAsync(p => p.Id == 3, ct); // Owsianka (seed)
            var grams = (draft.Calories / (double)product.KcalPer100g) * 100.0;
            meal.Ingredients.Add(new MealIngredient { FoodProductId = product.Id, Grams = grams });
        }

        db.MealEntries.Add(meal);
        await db.SaveChangesAsync(ct);
    }

    public async Task AddWorkoutDraftAsync(WorkoutDraft draft, CancellationToken ct)
    {
        await using var db = new AppDbContext();

        // Na razie draft.Title = nazwa typu, wybierzemy typ po nazwie (z seed)
        var type = await db.WorkoutTypes.FirstOrDefaultAsync(t => t.Name == draft.Title, ct)
                   ?? await db.WorkoutTypes.FirstAsync(t => t.Id == 1, ct); // fallback: Bieganie

        var workout = new WorkoutEntry
        {
            DateTime = draft.DateTime,
            WorkoutTypeId = type.Id,
            Minutes = draft.Minutes
        };

        db.WorkoutEntries.Add(workout);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteEntryAsync(EntryListItem item, DateTime day, CancellationToken ct)
    {
        // Proste usuwanie po dopasowaniu (czas+tytuł+rodzaj) — na razie wystarczy.
        // Docelowo dodamy Id do EntryListItem.
        await using var db = new AppDbContext();

        var date = day.Date;
        var next = date.AddDays(1);

        if (item.Kind == "Posiłek")
        {
            var entity = await db.MealEntries
                .Where(m => m.DateTime >= date && m.DateTime < next && m.Title == item.Title)
                .OrderByDescending(m => m.Id)
                .FirstOrDefaultAsync(ct);

            if (entity != null)
            {
                db.MealEntries.Remove(entity);
                await db.SaveChangesAsync(ct);
            }
        }
        else
        {
            var entity = await db.WorkoutEntries
                .Include(w => w.WorkoutType)
                .Where(w => w.DateTime >= date && w.DateTime < next && w.WorkoutType.Name == item.Title)
                .OrderByDescending(w => w.Id)
                .FirstOrDefaultAsync(ct);

            if (entity != null)
            {
                db.WorkoutEntries.Remove(entity);
                await db.SaveChangesAsync(ct);
            }
        }
    }

    private static double CalculateMealCalories(MealEntry meal)
    {
        double sum = 0;
        foreach (var i in meal.Ingredients)
            sum += (i.Grams / 100.0) * i.FoodProduct.KcalPer100g;
        return sum;
    }
}