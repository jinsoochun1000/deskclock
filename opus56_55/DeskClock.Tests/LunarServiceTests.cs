using DeskClock.Models;
using DeskClock.Services;

namespace DeskClock.Tests;

public class LunarServiceTests
{
    private readonly LunarService _s = new();

    [Fact]
    public void 오늘_2026_12_22는_음력_11월_14일()
    {
        var l = _s.ToLunar(new DateOnly(2026, 12, 22));
        Assert.Equal((11, 14, false), (l.Month, l.Day, l.IsLeapMonth));
        Assert.Equal("음력 11월 14일", _s.Format(l));
    }

    [Fact]
    public void 설날_2027_음력_1월1일은_양력_2월7일()
        => Assert.Equal(new DateOnly(2027, 2, 7), _s.ToSolar(2027, 1, 1, false));

    [Fact]
    public void 윤달이_있는_해_2025_윤6월_보정()
    {
        // 2025년은 윤6월. 윤6월 1일은 양력 2025-07-25, 7월 1일은 2025-08-23.
        var leap = _s.ToLunar(new DateOnly(2025, 7, 25));
        Assert.Equal((6, 1, true), (leap.Month, leap.Day, leap.IsLeapMonth));
        Assert.Equal("음력 윤6월 1일", _s.Format(leap));

        var seventh = _s.ToLunar(new DateOnly(2025, 8, 23));
        Assert.Equal((7, 1, false), (seventh.Month, seventh.Day, seventh.IsLeapMonth));

        // 추석(음력 8/15)은 윤달 이후라 밀림 보정이 필요: 2025-10-06
        Assert.Equal(new DateOnly(2025, 10, 6), _s.ToSolar(2025, 8, 15, false));
    }

    [Fact]
    public void 윤달_왕복변환()
    {
        Assert.Equal(new DateOnly(2025, 7, 25), _s.ToSolar(2025, 6, 1, true));
        Assert.Null(_s.ToSolar(2026, 6, 1, true));   // 2026년엔 윤달 없음
        Assert.Null(_s.ToSolar(2025, 5, 1, true));   // 윤5월은 없음
    }

    [Fact]
    public void 범위_내_모든_날짜_왕복변환_일치()
    {
        for (var d = new DateOnly(2020, 1, 1); d < new DateOnly(2031, 1, 1); d = d.AddDays(1))
        {
            var l = _s.ToLunar(d);
            Assert.Equal(d, _s.ToSolar(l.Year, l.Month, l.Day, l.IsLeapMonth));
        }
    }
}