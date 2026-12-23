namespace DeskClock.Domain.Models;

/// <summary>
/// 기기의 현재 시각 및 배터리 상태를 나타내는 불변 스냅샷입니다.
/// </summary>
public readonly record struct DeviceStatusSnapshot(
    DateTime Now,
    int BatteryPercent,
    bool IsCharging,
    bool IsFull);
