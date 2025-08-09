using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PoliciesApp
{
    public partial class Policies : INotifyPropertyChanged
    {
        public string Title { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;

        // Replaced SubItem1 & SubItem2 with a list for dynamic content
        public List<string> SubItems { get; set; } = new();

        private bool _isVisible;
        public bool IsVisible
        {
            get => _isVisible;
            set
            {
                if (_isVisible != value)
                {
                    _isVisible = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}