using Microsoft.Maui.Controls;

namespace JackNPoy
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            
            // Ensure navigation bar is hidden globally
            Shell.SetNavBarIsVisible(this, false);
        }
    }
}
