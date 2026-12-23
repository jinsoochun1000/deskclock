namespace DeskClock.Models;

/// <summary>월간 캘린더의 한 칸에 표시할 데이터.</summary>
public class CalendarDay
{
    public DateOnly Date { get; init; }
    /// <summary>표시 중인 달에 속하는지 (아니면 흐리게 표시).</summary>
    public bool IsCurrentMonth { get; init; }
    public bool IsToday { get; set; }
    /// <summary>공휴일(사용자 휴일 포함) 여부.</summary>
    public bool IsHoliday { get; init; }
    /// <summary>공휴일명 또는 기념일명 (없으면 null).</summary>
    public string? Label { get; init; }
    /// <summary>음력 표시 문자열 (매월 1일/15일만, 아니면 null).</summary>
    public string? LunarText { get; init; }
}