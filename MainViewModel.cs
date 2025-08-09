using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace PoliciesApp
{
    // FIX: Class marked as 'partial' to ensure AOT and Trimming compatibility.
    public partial class MainViewModel : INotifyPropertyChanged
    {
        private Policies? _oldPolicy;
        public ObservableCollection<Policies> Policies { get; set; }

        public MainViewModel()
        {
            // FIX: Simplified collection initialization.
            Policies = new()
            {
                new()
                {
                    Title = "Active Policy",
                    Icon = "icon_policy_active.png",
                    IsVisible = false,
                    SubItems = new()
                    {
                        "View Policy List",
                        "Download Policy Schedule",
                        "View premium receipt",
                        "View product benefits",
                        "Surrendering Policy",
                        "Mail me Policy"
                    }
                },
                new()
                {
                    Title = "Policy Change",
                    Icon = "icon_policy_change.png",
                    IsVisible = false,
                    SubItems = new() { "View Policy Changes", "Download Change Form" }
                },
                new()
                {
                    Title = "Lapsed Policy",
                    Icon = "icon_policy_lapsed.png",
                    IsVisible = false,
                    SubItems = new() { "View Lapsed Policies", "Request Revival" }
                },
                new()
                {
                    Title = "Payments",
                    Icon = "icon_policy_payments.png",
                    IsVisible = false,
                    SubItems = new() { "View Payment History", "Make a Payment" }
                }
            };
        }

        public void ShowOrHidePolicy(Policies policy)
        {
            if (_oldPolicy != null && _oldPolicy != policy)
            {
                _oldPolicy.IsVisible = false;
            }

            policy.IsVisible = !policy.IsVisible;

            _oldPolicy = policy.IsVisible ? policy : null;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}