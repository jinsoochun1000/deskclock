using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using AndroidX.Core.View;

namespace DeskClock;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        ApplyImmersive();
    }

    // 키보드, 알림창 등으로 시스템 바가 다시 나타난 뒤 포커스를 되찾으면 다시 숨긴다.
    public override void OnWindowFocusChanged(bool hasFocus)
    {
        base.OnWindowFocusChanged(hasFocus);
        if (hasFocus) ApplyImmersive();
    }

    /// <summary>상태바와 내비게이션바를 숨기는 전체화면(immersive sticky) 모드.</summary>
    private void ApplyImmersive()
    {
        if (Window?.DecorView == null) return;

        // 노치/펀치홀이 있는 기기에서도 가장자리까지 그린다 (API 28+).
        if (Build.VERSION.SdkInt >= BuildVersionCodes.P && Window.Attributes != null)
        {
            var attrs = Window.Attributes;
            attrs.LayoutInDisplayCutoutMode = LayoutInDisplayCutoutMode.ShortEdges;
            Window.Attributes = attrs;
        }

        // AndroidX 호환 API라 API 24부터 동작한다. 스와이프하면 잠깐 나타났다가 다시 숨겨진다.
        var controller = new WindowInsetsControllerCompat(Window, Window.DecorView);
        controller.SystemBarsBehavior = WindowInsetsControllerCompat.BehaviorShowTransientBarsBySwipe;
        controller.Hide(WindowInsetsCompat.Type.SystemBars());
    }
}