using DeskClock.Models;

namespace DeskClock.Services;

/// <summary>D-Day / 기념일 / 사용자 휴일 저장소 (SQLite).</summary>
public interface IEventRepository
{
    /// <summary>데이터가 바뀌면 발생 (캘린더/D-Day 갱신용).</summary>
    event Action? Changed;
    Task<List<DDayEvent>> GetAllAsync(EventKind? kind = null);
    Task SaveAsync(DDayEvent item);
    Task DeleteAsync(int id);
}