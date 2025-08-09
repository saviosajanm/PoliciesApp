namespace PoliciesApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        // CORRECTED IMPLEMENTATION:
        // We create a new Window and assign our AppShell to its Page property.
        // We DO NOT call base.CreateWindow().
        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new AppShell());

            // You can set other window properties here, for example:
            // window.Title = "Policies App";

            return window;
        }
    }
}