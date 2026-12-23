using DeskClock.Models;

namespace DeskClock.Services;

/// <summary>야간 모드 시간대 판정.</summary>
public static class NightMode
{
    /// <summary>
    /// timeOfDay가 야간 시간대면 true. 시작이 종료보다 늦으면(예: 23:00~06:00) 자정을 넘기는 구간으로 본다.
    /// 시작과 종료가 같으면 구간이 없는 것으로 본다. 종료 시각 정각은 야간이 아니다.
    /// </summary>
    public static bool IsActive(AppSettings s, TimeSpan timeOfDay)
    {
        if (!s.NightModeEnabled || s.NightStart == s.NightEnd) return false;
        return s.NightStart < s.NightEnd
            ? timeOfDay >= s.NightStart && timeOfDay < s.NightEnd
            : timeOfDay >= s.NightStart || timeOfDay < s.NightEnd;
    }
}