using System.Globalization;
using DeskClock.Models;

namespace DeskClock.Services;

/// <summary>
/// KoreanLunisolarCalendar 기반 음력 변환.
/// 이 달력은 윤달이 있는 해에 월 번호를 1~13으로 매기므로(윤달 이후 한 칸씩 밀림) 보정이 필요하다.
/// GetLeapMonth(year)가 L(≠0)이면 L번째 달이 윤달이고, 그 윤달의 실제 월은 L-1이다.
/// </summary>
public sealed class LunarService : ILunarService
{
    private readonly KoreanLunisolarCalendar _cal = new();

    public LunarDate ToLunar(DateOnly solar)
    {
        var dt = solar.ToDateTime(TimeOnly.MinValue);
        int year = _cal.GetYear(dt);
        int rawMonth = _cal.GetMonth(dt);
        int day = _cal.GetDayOfMonth(dt);
        int leap = _cal.GetLeapMonth(year);

        if (leap == 0 || rawMonth < leap) return new LunarDate(year, rawMonth, day, false);
        if (rawMonth == leap) return new LunarDate(year, rawMonth - 1, day, true);
        return new LunarDate(year, rawMonth - 1, day, false);
    }

    public DateOnly? ToSolar(int lunarYear, int lunarMonth, int lunarDay, bool isLeapMonth)
    {
        try
        {
            int leap = _cal.GetLeapMonth(lunarYear);
            int raw;
            if (isLeapMonth)
            {
                // 요청한 윤달이 그 해의 실제 윤달과 다르면 존재하지 않는 날짜
                if (leap == 0 || leap - 1 != lunarMonth) return null;
                raw = leap;
            }
            else
            {
                raw = (leap != 0 && lunarMonth >= leap) ? lunarMonth + 1 : lunarMonth;
            }
            var dt = _cal.ToDateTime(lunarYear, raw, lunarDay, 0, 0, 0, 0);
            return DateOnly.FromDateTime(dt);
        }
        catch (ArgumentOutOfRangeException)
        {
            // 지원 범위(1901~2050) 밖이거나 존재하지 않는 일(예: 29/30일이 없는 달)
            return null;
        }
    }

    public string Format(LunarDate l) => $"음력 {(l.IsLeapMonth ? "윤" : "")}{l.Month}월 {l.Day}일";
}