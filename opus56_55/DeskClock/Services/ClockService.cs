namespace DeskClock.Services;

/// <summary>
/// 다음 초 경계에 맞춰 단발 타이머를 다시 예약하는 방식으로 Tick을 발생시킨다.
/// 1초씩 더하지 않고 매번 DateTime.Now를 읽으므로 오차가 누적되지 않는다.
/// </summary>
public sealed class ClockService : IClockService, IDisposable
{
    private readonly object _lock = new();
    private Timer? _timer;
    private DateOnly _lastDate;
    private bool _running;

    public DateTime Now => DateTime.Now;
    public event Action? Ticked;
    public event Action? DateChanged;

    public void Start()
    {
        bool dateChanged = false;
        lock (_lock)
        {
            if (_running) return;
            _running = true;
            var today = DateOnly.FromDateTime(DateTime.Now);
            // 중지 중에 날짜가 바뀌었다면 복귀 즉시 알린다.
            if (_lastDate != default && _lastDate != today) dateChanged = true;
            _lastDate = today;
            Schedule();
        }
        if (dateChanged) DateChanged?.Invoke();
        // 시작/복귀 직후 즉시 한 번 갱신
        Ticked?.Invoke();
    }
    public void Stop()
    {
        lock (_lock)
        {
            _running = false;
            _timer?.Dispose();
            _timer = null;
        }
    }

    /// <summary>다음 초 경계까지 남은 시간만큼 대기하도록 예약한다.</summary>
    private void Schedule()
    {
        var now = DateTime.Now;
        // 다음 초 경계 + 소폭 여유(5ms)로 항상 새 초 안에서 깨어나도록 한다.
        var wait = 1000 - now.Millisecond + 5;
        _timer?.Dispose();
        _timer = new Timer(OnTimer, null, wait, Timeout.Infinite);
    }

    private void OnTimer(object? state)
    {
        lock (_lock)
        {
            if (!_running) return;
            Schedule();
        }
        var today = DateOnly.FromDateTime(DateTime.Now);
        if (today != _lastDate)
        {
            _lastDate = today;
            DateChanged?.Invoke();
        }
        Ticked?.Invoke();
    }

    public void Dispose() => Stop();
}