using DeskClock.Application.Interfaces;
using DeskClock.Domain.Models;

namespace DeskClock.Infrastructure.Services;

/// <summary>
/// MAUI Battery API를 사용하여 기기 상태를 조회하고 변경 이벤트를 전달합니다.
/// 배터리 API 사용이 불가능한 환경(권한 누락 등)에서도 앱이 중단되지 않도록 방어적으로 동작합니다.
/// </summary>
public sealed class MauiDeviceInfoService : IDeviceInfoService
{
    private bool _disposed;
    private bool _subscribed;

    public event Action<DeviceStatusSnapshot>? StatusChanged;

    public MauiDeviceInfoService()
    {
        try
        {
            Battery.Default.BatteryInfoChanged += OnBatteryInfoChanged;
            _subscribed = true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[DeskClock] Battery 이벤트 구독 실패: {ex.Message}");
        }
    }

    public DeviceStatusSnapshot GetCurrentSnapshot()
    {
        var percent = -1;
        var isCharging = false;
        var isFull = false;

        try
        {
            var level = Battery.Default.ChargeLevel;
            percent = level >= 0 ? (int)Math.Round(level * 100) : -1;
            var state = Battery.Default.State;
            isCharging = state == BatteryState.Charging;
            isFull = state == BatteryState.Full;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[DeskClock] Battery 정보 조회 실패: {ex.Message}");
        }

        return new DeviceStatusSnapshot(
            Now: DateTime.Now,
            BatteryPercent: percent,
            IsCharging: isCharging,
            IsFull: isFull);
    }

    private void OnBatteryInfoChanged(object? sender, BatteryInfoChangedEventArgs e)
    {
        if (_disposed) return;
        StatusChanged?.Invoke(GetCurrentSnapshot());
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        if (_subscribed)
        {
            try
            {
                Battery.Default.BatteryInfoChanged -= OnBatteryInfoChanged;
            }
            catch
            {
                // 해제 실패는 무시
            }
        }
    }
}
