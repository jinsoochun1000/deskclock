using DeskClock.Models;
using DeskClock.Services;

namespace DeskClock.Tests;

public class NightModeTests
{
    private static AppSettings S(string start, string end, bool enabled = true) => new()
    {
        NightModeEnabled = enabled, NightStart = TimeSpan.Parse(start), NightEnd = TimeSpan.Parse(end),
    };
    private static TimeSpan T(string t) => TimeSpan.Parse(t);

    [Theory]
    [InlineData("23:00", true)]
    [InlineData("23:59", true)]
    [InlineData("00:00", true)]
    [InlineData("05:59", true)]
    [InlineData("06:00", false)]   // 종료 정각은 야간 아님
    [InlineData("12:00", false)]
    [InlineData("22:59", false)]
    public void 자정을_넘는_기본_시간대(string now, bool expected)
        => Assert.Equal(expected, NightMode.IsActive(S("23:00", "06:00"), T(now)));

    [Theory]
    [InlineData("13:00", true)]
    [InlineData("12:59", false)]
    [InlineData("14:00", false)]
    public void 같은_날_안의_시간대(string now, bool expected)
        => Assert.Equal(expected, NightMode.IsActive(S("13:00", "14:00"), T(now)));

    [Fact]
    public void 사용_안함이거나_시작_종료가_같으면_항상_false()
    {
        Assert.False(NightMode.IsActive(S("23:00", "06:00", enabled: false), T("01:00")));
        Assert.False(NightMode.IsActive(S("06:00", "06:00"), T("06:00")));
    }
}