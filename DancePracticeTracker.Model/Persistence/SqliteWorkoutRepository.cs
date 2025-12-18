using DancePracticeTracker.Model.Data;
using DancePracticeTracker.Model.Models;
using SQLite;

namespace DancePracticeTracker.Model.Persistence;

public class SqliteWorkoutRepository : IWorkoutRepository
{
    private readonly SQLiteAsyncConnection _db;
    private bool _initialized;

    public SqliteWorkoutRepository(string dbPath)
    {
        _db = new SQLiteAsyncConnection(dbPath);
    }

    public async Task InitializeAsync()
    {
        if (_initialized) return;
        await _db.CreateTableAsync<WorkoutEntity>();
        _initialized = true;
    }

    public async Task AddAsync(Workout workout)
    {
        await InitializeAsync();
        await _db.InsertAsync(WorkoutEntity.FromModel(workout));
    }

    public async Task<IReadOnlyList<Workout>> GetAllAsync()
    {
        await InitializeAsync();
        var rows = await _db.Table<WorkoutEntity>()
            .OrderByDescending(x => x.DateTicks)
            .ToListAsync();

        return rows.Select(r => r.ToModel()).ToList();
    }

    [SQLite.Table("Workouts")]
    private class WorkoutEntity
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public long DateTicks { get; set; }
        public string Name { get; set; } = "";
        public int DurationMinutes { get; set; }
        public string Difficulty { get; set; } = "Easy";
        public string Notes { get; set; } = "";
        public string? ImagePath { get; set; }

        public static WorkoutEntity FromModel(Workout w) => new()
        {
            Id = w.Id,
            DateTicks = w.Date.Ticks,
            Name = w.Name,
            DurationMinutes = w.DurationMinutes,
            Difficulty = w.Difficulty,
            Notes = w.Notes,
            ImagePath = w.ImagePath
        };

        public Workout ToModel() => new()
        {
            Id = Id,
            Date = new DateTime(DateTicks),
            Name = Name,
            DurationMinutes = DurationMinutes,
            Difficulty = Difficulty,
            Notes = Notes,
            ImagePath = ImagePath
        };
    }
    public async Task<Workout?> GetByIdAsync(int id)
    {
        await InitializeAsync();
        var row = await _db.Table<WorkoutEntity>()
            .Where(x => x.Id == id)
            .FirstOrDefaultAsync();

        return row?.ToModel();
    }

    public async Task UpdateAsync(Workout workout)
    {
        await InitializeAsync();
        await _db.UpdateAsync(WorkoutEntity.FromModel(workout));
    }
}
