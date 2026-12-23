namespace DeskClock.Services;

/// <summary>앱이 백그라운드로 가거나 돌아온 것을 Blazor 컴포넌트에 알린다.</summary>
public interface IAppLifecycleService
{
    /// <summary>앱이 화면에서 사라짐(백그라운드).</summary>
    event Action? Paused;
    /// <summary>앱이 다시 보임(복귀).</summary>
    event Action? Resumed;
    void RaisePaused();
    void RaiseResumed();
}

public sealed class AppLifecycleService : IAppLifecycleService
{
    public event Action? Paused;
    public event Action? Resumed;
    public void RaisePaused() => Paused?.Invoke();
    public void RaiseResumed() => Resumed?.Invoke();
}