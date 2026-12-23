namespace DeskClock.Services;

/// <summary>시간 공급 및 초/자정 경계 알림.</summary>
public interface IClockService
{
    /// <summary>현재 시각. 호출할 때마다 DateTime.Now를 읽는다.</summary>
    DateTime Now { get; }
    /// <summary>다음 초 경계마다 발생.</summary>
    event Action? Ticked;
    /// <summary>자정을 넘어 날짜가 바뀌면 발생.</summary>
    event Action? DateChanged;
    /// <summary>타이머 시작 (이미 실행 중이면 무시).</summary>
    void Start();
    /// <summary>타이머 중지 (백그라운드 진입 시).</summary>
    void Stop();
}