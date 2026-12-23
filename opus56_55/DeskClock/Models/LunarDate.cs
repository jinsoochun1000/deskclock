namespace DeskClock.Models;

/// <summary>음력 날짜. Month는 윤달 보정이 끝난 실제 월 번호(1~12).</summary>
public readonly record struct LunarDate(int Year, int Month, int Day, bool IsLeapMonth);