using System.Globalization;

namespace DeskClock.Domain.Services;

/// <summary>
/// 오프라인 환경에서 대한민국 양력/음력 공휴일을 계산합니다.
/// </summary>
public static class KoreanHolidayProvider
{
    private static readonly KoreanLunisolarCalendar LunarCalendar = new();

    public static HashSet<DateOnly> GetHolidays(int year)
    {
        var holidays = new HashSet<DateOnly>
        {
            new(year, 1, 1),   // 신정
            new(year, 3, 1),   // 삼일절
            new(year, 5, 5),   // 어린이날
            new(year, 6, 6),   // 현충일
            new(year, 8, 15),  // 광복절
            new(year, 10, 3),  // 개천절
            new(year, 10, 9),  // 한글날
            new(year, 12, 25), // 성탄절
        };

        // 음력 공휴일 (설날 연휴, 부처님오신날, 추석 연휴)
        var seollal = ToSolarDate(year, 1, 1);
        if (seollal is not null)
        {
            holidays.Add(seollal.Value.AddDays(-1));
            holidays.Add(seollal.Value);
            holidays.Add(seollal.Value.AddDays(1));
        }

        var buddhaDay = ToSolarDate(year, 4, 8);
        if (buddhaDay is not null)
        {
            holidays.Add(buddhaDay.Value);
        }

        var chuseok = ToSolarDate(year, 8, 15);
        if (chuseok is not null)
        {
            holidays.Add(chuseok.Value.AddDays(-1));
            holidays.Add(chuseok.Value);
            holidays.Add(chuseok.Value.AddDays(1));
        }

        return holidays;
    }

    private static DateOnly? ToSolarDate(int lunarYear, int lunarMonth, int lunarDay)
    {
        try
        {
            var leapMonth = LunarCalendar.GetLeapMonth(lunarYear);
            var actualMonth = (leapMonth > 0 && lunarMonth >= leapMonth)
                ? lunarMonth + 1
                : lunarMonth;

            var dt = LunarCalendar.ToDateTime(lunarYear, actualMonth, lunarDay, 0, 0, 0, 0);
            return DateOnly.FromDateTime(dt);
        }
        catch
        {
            return null;
        }
    }
}
