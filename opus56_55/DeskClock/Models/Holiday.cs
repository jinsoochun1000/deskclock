namespace DeskClock.Models;

/// <summary>공휴일 한 건.</summary>
/// <param name="Date">양력 날짜</param>
/// <param name="Name">공휴일 이름 (대체공휴일은 "대체공휴일(설날)" 형식)</param>
/// <param name="IsSubstitute">대체공휴일 여부</param>
public readonly record struct Holiday(DateOnly Date, string Name, bool IsSubstitute = false);