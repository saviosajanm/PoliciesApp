namespace PoliciesApp;

public partial class HomePage : ContentPage
{
    private bool _isNavigating = false;

    public HomePage()
    {
        InitializeComponent();
    }

    private async void DashMyPolicies_Click(object sender, TappedEventArgs e)
    {
        if (_isNavigating) return;

        _isNavigating = true;
        await Shell.Current.GoToAsync(nameof(MyPolicies));
        _isNavigating = false;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _isNavigating = false;
    }
}