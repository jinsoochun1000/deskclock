using DeskClock.Models;

namespace DeskClock.Services;

/// <summary>앱 설정 읽기/쓰기 (Preferences).</summary>
public interface ISettingsService
{
    /// <summary>현재 설정 (메모리 캐시).</summary>
    AppSettings Current { get; }
    /// <summary>설정이 저장되면 발생.</summary>
    event Action? Changed;
    /// <summary>설정을 Preferences에 저장하고 Changed를 발생시킨다.</summary>
    void Save(AppSettings settings);
}