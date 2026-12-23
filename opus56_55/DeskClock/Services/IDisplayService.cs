namespace DeskClock.Services;

/// <summary>화면 관련 플랫폼 기능 (화면 켜짐 유지, 야간 밝기).</summary>
public interface IDisplayService
{
    /// <summary>화면 켜짐 유지. 메인 화면에서만 켠다.</summary>
    void SetKeepScreenOn(bool on);
    /// <summary>true면 이 앱 창의 밝기를 최저 수준으로, false면 시스템 설정으로 되돌린다.</summary>
    void SetNightDim(bool on);
}