namespace DeskClock;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        DeviceDisplay.Current.KeepScreenOn = true;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        DeviceDisplay.Current.KeepScreenOn = true;
    }
}
