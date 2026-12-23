using DeskClock.Services;

namespace DeskClock;

public partial class App : Application
{
	private readonly IAppLifecycleService _lifecycle;

	public App(IAppLifecycleService lifecycle)
	{
		_lifecycle = lifecycle;
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		var window = new Window(new MainPage()) { Title = "DeskClock" };
		// 백그라운드(Stopped)에서는 타이머를 멈추고, 복귀(Resumed)하면 즉시 갱신하도록 컴포넌트에 알린다.
		window.Stopped += (_, _) => _lifecycle.RaisePaused();
		window.Resumed += (_, _) => _lifecycle.RaiseResumed();
		return window;
	}
}