using DeskClock.Domain.Models;

namespace DeskClock.Application.Interfaces;

/// <summary>
/// 기기의 배터리 및 시간 정보를 제공하는 서비스 인터페이스입니다.
/// </summary>
public interface IDeviceInfoService : IDisposable
{
    DeviceStatusSnapshot GetCurrentSnapshot();
    event Action<DeviceStatusSnapshot>? StatusChanged;
}
