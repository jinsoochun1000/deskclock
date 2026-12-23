using DeskClock.Models;

namespace DeskClock.Services;

/// <summary>공휴일 계산 (연도별 캐시).</summary>
public interface IHolidayService
{
    /// <summary>해당 연도의 법정 공휴일(대체공휴일 포함)을 날짜순으로 반환.</summary>
    IReadOnlyList<Holiday> GetHolidays(int year);
    /// <summary>해당 날짜가 법정 공휴일이면 true.</summary>
    bool TryGetHoliday(DateOnly date, out Holiday holiday);
}