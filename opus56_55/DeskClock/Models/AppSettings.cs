namespace DeskClock.Models;

/// <summary>앱 설정 값 (Preferences에 저장).</summary>
public class AppSettings
{
    /// <summary>true면 24시간제, false면 12시간제(오전/오후).</summary>
    public bool Use24Hour { get; set; } = true;
    /// <summary>초 표시 여부.</summary>
    public bool ShowSeconds { get; set; } = true;
    /// <summary>테마: "dark"(기본) 또는 "light".</summary>
    public string Theme { get; set; } = "dark";
    /// <summary>야간 모드 사용 여부.</summary>
    public bool NightModeEnabled { get; set; } = true;
    /// <summary>야간 모드 시작 시각 (기본 23:00).</summary>
    public TimeSpan NightStart { get; set; } = new(23, 0, 0);
    /// <summary>야간 모드 종료 시각 (기본 06:00).</summary>
    public TimeSpan NightEnd { get; set; } = new(6, 0, 0);
}