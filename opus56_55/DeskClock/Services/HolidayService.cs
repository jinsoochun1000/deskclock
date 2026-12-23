using DeskClock.Models;

namespace DeskClock.Services;

/// <summary>
/// 공휴일 계산 (2026년 5월 이후 규칙 기준). 연도별로 결과를 캐시한다.
/// </summary>
public sealed class HolidayService : IHolidayService
{
    // 양력 고정 공휴일: (월, 일, 이름, 대체공휴일 적용 여부)
    private static readonly (int M, int D, string Name, bool Sub)[] Fixed =
    {
        (1, 1, "신정", false),
        (3, 1, "삼일절", true),
        (5, 1, "노동절", true),
        (5, 5, "어린이날", true),
        (6, 6, "현충일", false),
        (7, 17, "제헌절", true),
        (8, 15, "광복절", true),
        (10, 3, "개천절", true),
        (10, 9, "한글날", true),
        (12, 25, "성탄절", true),
    };

    /// <summary>하나의 공휴일(연휴 포함) 묶음. 대체공휴일 판정 단위.</summary>
    private sealed class Group
    {
        public string Name = "";
        public List<DateOnly> Days = new();
        public bool IsFamilyHoliday;   // 설·추석 연휴: 일요일만 대체 (토요일 제외)
        public bool SubApplies;
        public DateOnly End => Days[^1];
    }

    private sealed class YearData
    {
        public List<Holiday> List = new();
        public Dictionary<DateOnly, Holiday> ByDate = new();
    }

    private readonly ILunarService _lunar;
    private readonly Dictionary<int, YearData> _cache = new();
    private readonly object _lock = new();

    public HolidayService(ILunarService lunar) => _lunar = lunar;

    public IReadOnlyList<Holiday> GetHolidays(int year) => Get(year).List;

    public bool TryGetHoliday(DateOnly date, out Holiday holiday)
        => Get(date.Year).ByDate.TryGetValue(date, out holiday);

    private YearData Get(int year)
    {
        lock (_lock)
        {
            if (!_cache.TryGetValue(year, out var data))
                _cache[year] = data = Build(year);
            return data;
        }
    }

    private YearData Build(int year)
    {
        var groups = new List<Group>();

        foreach (var (m, d, name, sub) in Fixed)
            groups.Add(new Group { Name = name, SubApplies = sub, Days = { new DateOnly(year, m, d) } });

        // 음력 공휴일 (지원 범위 밖 연도는 변환 결과가 null이라 자동으로 빠진다)
        AddLunar(groups, year, 1, 1, "설날", family: true);
        AddLunar(groups, year, 8, 15, "추석", family: true);
        AddLunar(groups, year, 4, 8, "부처님오신날", family: false);

        // 날짜별 공휴일 개수 (겹침 판정용)
        var count = new Dictionary<DateOnly, int>();
        foreach (var g in groups)
            foreach (var day in g.Days)
                count[day] = count.GetValueOrDefault(day) + 1;

        // 대체공휴일 대상 판정 후 종료일 순서대로 날짜 배정
        var occupied = new HashSet<DateOnly>(count.Keys);
        var subs = new List<Holiday>();
        foreach (var g in groups.Where(g => g.SubApplies).OrderBy(g => g.End))
        {
            bool needs = g.Days.Any(day =>
                count[day] > 1 ||
                day.DayOfWeek == DayOfWeek.Sunday ||
                (!g.IsFamilyHoliday && day.DayOfWeek == DayOfWeek.Saturday));
            if (!needs) continue;

            var cand = g.End.AddDays(1);
            while (cand.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday || occupied.Contains(cand))
                cand = cand.AddDays(1);
            occupied.Add(cand);
            subs.Add(new Holiday(cand, $"대체공휴일({g.Name})", true));
        }

        var data = new YearData();
        foreach (var g in groups)
            foreach (var day in g.Days)
                if (day.Year == year)
                    data.List.Add(new Holiday(day, g.Days.Count > 1 && day != g.Days[1] ? g.Name + " 연휴" : g.Name));
        data.List.AddRange(subs.Where(s => s.Date.Year == year));
        data.List.Sort((a, b) => a.Date.CompareTo(b.Date));

        // 같은 날 겹치면 일반 공휴일을 우선 노출
        foreach (var h in data.List)
            data.ByDate.TryAdd(h.Date, h);
        return data;
    }

    private void AddLunar(List<Group> groups, int year, int month, int day, string name, bool family)
    {
        var solar = _lunar.ToSolar(year, month, day, false);
        if (solar is not { } s) return;

        var g = new Group { Name = name, SubApplies = true, IsFamilyHoliday = family };
        if (family)
        {
            // 설날·추석: 전날, 당일, 다음날 3일 연휴 (Days[1]이 당일)
            g.Days.Add(s.AddDays(-1));
            g.Days.Add(s);
            g.Days.Add(s.AddDays(1));
        }
        else
        {
            g.Days.Add(s);
        }
        groups.Add(g);
    }
}