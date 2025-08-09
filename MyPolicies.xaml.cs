namespace PoliciesApp;

public partial class MyPolicies : ContentPage
{
    public MyPolicies()
    {
        InitializeComponent();
    }

    private async void TitleViewBcakButton_Click(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    // Updated event handler to be more robust
    private void Policy_Tapped(object sender, TappedEventArgs e)
    {
        // Get the data context (the specific policy) from the TappedEventArgs parameter
        if (e.Parameter is not Policies selectedPolicy) return;
        if (BindingContext is not MainViewModel vm) return;

        vm.ShowOrHidePolicy(selectedPolicy);
    }
}