namespace PoliciesApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            // Register the route for the MyPolicies page
            Routing.RegisterRoute(nameof(MyPolicies), typeof(MyPolicies));
        }
    }
}