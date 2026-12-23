using DeskClock.Models;

namespace DeskClock.Services;

/// <summary>D-Day/기념일/사용자 휴일의 날짜 계산 보조 (양력·음력, 매년 반복 처리).</summary>
public static class EventDateResolver
{
    /// <summary>today 이후(당일 포함) 가장 가까운 발생일. 없으면 null.</summary>
    public static DateOnly? NextOccurrence(DDayEvent e, DateOnly today, ILunarService lunar)
    {
        if (!e.IsYearly)
        {
            var d = Resolve(e, e.Year, lunar);
            return d is { } x && x >= today ? x : null;
        }
        // 음력 12월은 양력 다음 해 1~2월일 수 있어 전년도부터 확인한다.
        for (int y = today.Year - 1; y <= today.Year + 2; y++)
            if (Resolve(e, y, lunar) is { } d && d >= today) return d;
        return null;
    }

    /// <summary>해당 연도(음력이면 음력 연도)의 양력 날짜. 존재하지 않으면 null.</summary>
    private static DateOnly? Resolve(DDayEvent e, int year, ILunarService lunar)
    {
        if (e.IsLunar) return lunar.ToSolar(year, e.Month, e.Day, e.IsLeapMonth);
        try { return new DateOnly(year, e.Month, e.Day); }
        catch (ArgumentOutOfRangeException) { return null; }   // 윤일(2/29)이 없는 해
    }

    /// <summary>특정 날짜가 이 항목의 날짜인지. lunar는 해당 날짜의 음력(변환 불가면 null).</summary>
    public static bool Matches(DDayEvent e, DateOnly date, LunarDate? lunar)
    {
        if (e.IsLunar)
        {
            return lunar is { } l && l.Month == e.Month && l.Day == e.Day
                && l.IsLeapMonth == e.IsLeapMonth && (e.IsYearly || l.Year == e.Year);
        }
        return date.Month == e.Month && date.Day == e.Day && (e.IsYearly || date.Year == e.Year);
    }
}