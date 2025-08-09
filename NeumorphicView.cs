using Microsoft.Maui.Controls;

namespace PoliciesApp
{
    // This is a simple ContentView that will act as the host for our complex style.
    // By inheriting from ContentView, we can now correctly apply a ControlTemplate to it.
    public class NeumorphicView : ContentView
    {
        // We still need this property so we can set padding on the content.
        public static readonly BindableProperty InnerPaddingProperty =
            BindableProperty.Create(nameof(InnerPadding), typeof(Thickness), typeof(NeumorphicView), new Thickness(0));

        public Thickness InnerPadding
        {
            get => (Thickness)GetValue(InnerPaddingProperty);
            set => SetValue(InnerPaddingProperty, value);
        }
    }
}