using DeskClock.Services;

namespace DeskClock.Tests;

public class HolidayServiceTests
{
    private readonly HolidayService _h = new(new LunarService());

    private static DateOnly D(int y, int m, int d) => new(y, m, d);

    [Fact]
    public void 일곱개의_대체공휴일_2027()
    {
        var subs = _h.GetHolidays(2027).Where(h => h.IsSubstitute).Select(h => h.Date).ToList();
        var expected = new[] { D(2027,2,9), D(2027,5,3), D(2027,7,19), D(2027,8,16), D(2027,10,4), D(2027,10,11), D(2027,12,27) };
        Assert.Equal(expected, subs);
    }

    [Fact]
    public void 설날_추석_2027()
    {
        var list = _h.GetHolidays(2027);
        Assert.Contains(list, h => h.Date == D(2027, 2, 7) && h.Name == "설날");
        Assert.Contains(list, h => h.Date == D(2027, 2, 6) && h.Name == "설날 연휴");
        Assert.Contains(list, h => h.Date == D(2027, 2, 8) && h.Name == "설날 연휴");
        Assert.Contains(list, h => h.Date == D(2027, 9, 15) && h.Name == "추석");
    }

    [Fact]
    public void 현충일_일요일은_대체공휴일_없음()
    {
        Assert.True(_h.TryGetHoliday(D(2027, 6, 6), out var h));
        Assert.Equal("현충일", h.Name);
        Assert.False(_h.TryGetHoliday(D(2027, 6, 7), out _));
    }

    [Fact]
    public void 신정은_대체공휴일_없음()
    {
        // 2023-01-01 일요일
        Assert.False(_h.TryGetHoliday(D(2023, 1, 2), out _));
    }

    [Fact]
    public void 설날연휴가_토요일과만_겹치면_대체없음_일요일이면_있음()
    {
        // 2027: 설 연휴 2/6(토),2/7(일),2/8(월) → 일요일 포함이므로 2/9 대체
        Assert.True(_h.TryGetHoliday(D(2027, 2, 9), out var h));
        Assert.True(h.IsSubstitute);
        // 2026: 설 연휴 2/16(월)~2/18(수), 겹침 없음
        Assert.DoesNotContain(_h.GetHolidays(2026), x => x.IsSubstitute && x.Date.Month == 2);
    }

    [Fact]
    public void 연도_캐시는_같은_인스턴스를_반환()
        => Assert.Same(_h.GetHolidays(2027), _h.GetHolidays(2027));

    [Fact]
    public void 공휴일_목록은_날짜순이고_중복없음()
    {
        var l = _h.GetHolidays(2027);
        Assert.Equal(l.OrderBy(x => x.Date).ToList(), l.ToList());
        Assert.Equal(l.Count, l.Select(x => x.Date).Distinct().Count());
    }

    [Fact]
    public void 지원범위_밖_연도도_예외없이_고정공휴일만()
    {
        Assert.NotEmpty(_h.GetHolidays(2100));
    }
}