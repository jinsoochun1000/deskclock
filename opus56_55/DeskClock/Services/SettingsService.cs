using DeskClock.Models;

namespace DeskClock.Services;

/// <summary>Preferences 기반 설정 저장소.</summary>
public sealed class SettingsService : ISettingsService
{
    public AppSettings Current { get; private set; }
    public event Action? Changed;

    public SettingsService() => Current = Load();

    private static AppSettings Load()
    {
        var d = new AppSettings();
        return new AppSettings
        {
            Use24Hour = Preferences.Get(nameof(AppSettings.Use24Hour), d.Use24Hour),
            ShowSeconds = Preferences.Get(nameof(AppSettings.ShowSeconds), d.ShowSeconds),
            Theme = Preferences.Get(nameof(AppSettings.Theme), d.Theme),
            NightModeEnabled = Preferences.Get(nameof(AppSettings.NightModeEnabled), d.NightModeEnabled),
            NightStart = TimeSpan.FromMinutes(Preferences.Get(nameof(AppSettings.NightStart), (int)d.NightStart.TotalMinutes)),
            NightEnd = TimeSpan.FromMinutes(Preferences.Get(nameof(AppSettings.NightEnd), (int)d.NightEnd.TotalMinutes)),
        };
    }

    public void Save(AppSettings s)
    {
        Preferences.Set(nameof(AppSettings.Use24Hour), s.Use24Hour);
        Preferences.Set(nameof(AppSettings.ShowSeconds), s.ShowSeconds);
        Preferences.Set(nameof(AppSettings.Theme), s.Theme);
        Preferences.Set(nameof(AppSettings.NightModeEnabled), s.NightModeEnabled);
        Preferences.Set(nameof(AppSettings.NightStart), (int)s.NightStart.TotalMinutes);
        Preferences.Set(nameof(AppSettings.NightEnd), (int)s.NightEnd.TotalMinutes);
        Current = s;
        Changed?.Invoke();
    }
}