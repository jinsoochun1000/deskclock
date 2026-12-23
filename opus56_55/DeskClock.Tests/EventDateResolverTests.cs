using DeskClock.Models;
using DeskClock.Services;

namespace DeskClock.Tests;

public class EventDateResolverTests
{
    private readonly LunarService _l = new();
    private static DateOnly D(int y, int m, int d) => new(y, m, d);

    private static DDayEvent Solar(int y, int m, int d, bool yearly) => new() { Year = y, Month = m, Day = d, IsYearly = yearly };
    private static DDayEvent Lunar(int y, int m, int d, bool yearly, bool leap = false) => new() { Year = y, Month = m, Day = d, IsYearly = yearly, IsLunar = true, IsLeapMonth = leap };

    [Fact]
    public void 양력_매년_올해_지났으면_내년()
    {
        Assert.Equal(D(2027, 3, 5), EventDateResolver.NextOccurrence(Solar(2000, 3, 5, true), D(2026, 12, 22), _l));
        Assert.Equal(D(2026, 12, 25), EventDateResolver.NextOccurrence(Solar(2000, 12, 25, true), D(2026, 12, 22), _l));
    }

    [Fact]
    public void 당일은_D_Day로_포함()
        => Assert.Equal(D(2026, 12, 22), EventDateResolver.NextOccurrence(Solar(2000, 12, 22, true), D(2026, 12, 22), _l));

    [Fact]
    public void 반복없는_지난_날짜는_null()
    {
        Assert.Null(EventDateResolver.NextOccurrence(Solar(2026, 12, 21, false), D(2026, 12, 22), _l));
        Assert.Equal(D(2027, 1, 1), EventDateResolver.NextOccurrence(Solar(2027, 1, 1, false), D(2026, 12, 22), _l));
    }

    [Fact]
    public void 양력_2월29일은_윤년에만()
        => Assert.Equal(D(2028, 2, 29), EventDateResolver.NextOccurrence(Solar(2000, 2, 29, true), D(2026, 12, 22), _l));

    [Fact]
    public void 음력_매년_설날()
        => Assert.Equal(D(2027, 2, 7), EventDateResolver.NextOccurrence(Lunar(2000, 1, 1, true), D(2026, 12, 22), _l));

    [Fact]
    public void 음력_12월은_양력_다음해로_넘어갈_수_있음()
    {
        // 음력 2026년 12월 20일은 양력 2027년 1월. 오늘이 2027-01-05이어도 찾아야 한다.
        var expected = _l.ToSolar(2026, 12, 20, false)!.Value;
        Assert.Equal(2027, expected.Year);
        Assert.Equal(expected, EventDateResolver.NextOccurrence(Lunar(2000, 12, 20, true), D(2027, 1, 5), _l));
    }

    [Fact]
    public void 음력_반복없음_존재하지_않는_윤달은_null()
        => Assert.Null(EventDateResolver.NextOccurrence(Lunar(2026, 6, 1, false, leap: true), D(2026, 1, 1), _l));

    [Fact]
    public void Matches_양력_반복과_일회성()
    {
        Assert.True(EventDateResolver.Matches(Solar(2000, 3, 5, true), D(2027, 3, 5), null));
        Assert.False(EventDateResolver.Matches(Solar(2026, 3, 5, false), D(2027, 3, 5), null));
        Assert.True(EventDateResolver.Matches(Solar(2027, 3, 5, false), D(2027, 3, 5), null));
    }

    [Fact]
    public void Matches_음력_윤달_구분()
    {
        var leapDay = _l.ToLunar(D(2025, 7, 25));     // 음력 윤6월 1일
        var normalDay = _l.ToLunar(D(2025, 6, 25));   // 음력 6월 1일
        Assert.True(EventDateResolver.Matches(Lunar(2000, 6, 1, true, leap: true), D(2025, 7, 25), leapDay));
        Assert.False(EventDateResolver.Matches(Lunar(2000, 6, 1, true, leap: false), D(2025, 7, 25), leapDay));
        Assert.True(EventDateResolver.Matches(Lunar(2000, 6, 1, true), D(2025, 6, 25), normalDay));
        Assert.False(EventDateResolver.Matches(Lunar(2000, 6, 1, true), D(2025, 6, 25), null));
    }
}