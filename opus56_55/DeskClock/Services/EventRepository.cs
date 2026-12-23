using DeskClock.Models;
using SQLite;

namespace DeskClock.Services;

/// <summary>sqlite-net-pcl 기반 저장소. 연결은 처음 사용할 때 한 번만 초기화한다.</summary>
public sealed class EventRepository : IEventRepository
{
    private SQLiteAsyncConnection? _db;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    public event Action? Changed;

    private async Task<SQLiteAsyncConnection> GetDbAsync()
    {
        if (_db != null) return _db;
        await _initLock.WaitAsync();
        try
        {
            if (_db == null)
            {
                var path = Path.Combine(FileSystem.AppDataDirectory, "deskclock.db3");
                var db = new SQLiteAsyncConnection(path);
                await db.CreateTableAsync<DDayEvent>();
                _db = db;
            }
            return _db;
        }
        finally { _initLock.Release(); }
    }

    public async Task<List<DDayEvent>> GetAllAsync(EventKind? kind = null)
    {
        var db = await GetDbAsync();
        var q = db.Table<DDayEvent>();
        if (kind is { } k) q = q.Where(e => e.Kind == k);
        return await q.ToListAsync();
    }

    public async Task SaveAsync(DDayEvent item)
    {
        var db = await GetDbAsync();
        if (item.Id == 0) await db.InsertAsync(item); else await db.UpdateAsync(item);
        Changed?.Invoke();
    }

    public async Task DeleteAsync(int id)
    {
        var db = await GetDbAsync();
        await db.DeleteAsync<DDayEvent>(id);
        Changed?.Invoke();
    }
}