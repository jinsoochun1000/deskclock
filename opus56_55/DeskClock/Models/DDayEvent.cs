using SQLite;

namespace DeskClock.Models;

/// <summary>저장되는 항목의 종류.</summary>
public enum EventKind
{
    /// <summary>D-Day (메인 시계 영역에 표시).</summary>
    DDay = 0,
    /// <summary>기념일 (캘린더 날짜 아래에 표시).</summary>
    Anniversary = 1,
    /// <summary>사용자 휴일 (임시공휴일, 선거일 등).</summary>
    UserHoliday = 2,
}

/// <summary>D-Day / 기념일 / 사용자 휴일 한 건 (SQLite 테이블).</summary>
public class DDayEvent
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public EventKind Kind { get; set; }
    /// <summary>양력/음력 여부. true면 Month/Day는 음력 기준.</summary>
    public bool IsLunar { get; set; }
    /// <summary>음력 윤달 여부 (IsLunar일 때만 의미 있음).</summary>
    public bool IsLeapMonth { get; set; }
    /// <summary>매년 반복 여부.</summary>
    public bool IsYearly { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public int Day { get; set; }
}