using DeskClock.Models;

namespace DeskClock.Services;

/// <summary>양력 ↔ 음력 변환 (KoreanLunisolarCalendar 기반).</summary>
public interface ILunarService
{
    /// <summary>양력 날짜를 음력으로 변환. 윤달 보정된 월 번호를 반환한다.</summary>
    LunarDate ToLunar(DateOnly solar);
    /// <summary>음력 날짜를 양력으로 변환. 해당 날짜가 없으면 null.</summary>
    DateOnly? ToSolar(int lunarYear, int lunarMonth, int lunarDay, bool isLeapMonth);
    /// <summary>"음력 11월 14일" / "음력 윤4월 8일" 형식의 문자열.</summary>
    string Format(LunarDate lunar);
}