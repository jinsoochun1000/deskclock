using Android.Views;

namespace DeskClock.Services;

/// <summary>Android 구현. 창 속성은 반드시 UI 스레드에서 바꾼다.</summary>
public sealed class DisplayService : IDisplayService
{
    // 일부 기기는 0이면 백라이트가 꺼지므로 아주 낮은 값을 쓴다.
    private const float NightBrightness = 0.02f;

    public void SetKeepScreenOn(bool on)
        => MainThread.BeginInvokeOnMainThread(() => DeviceDisplay.Current.KeepScreenOn = on);

    public void SetNightDim(bool on)
        => MainThread.BeginInvokeOnMainThread(() =>
        {
            var window = Platform.CurrentActivity?.Window;
            var attrs = window?.Attributes;
            if (window == null || attrs == null) return;
            // BrightnessOverrideNone(-1)이면 시스템 밝기를 따른다.
            attrs.ScreenBrightness = on ? NightBrightness : WindowManagerLayoutParams.BrightnessOverrideNone;
            window.Attributes = attrs;
        });
}