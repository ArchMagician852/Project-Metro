using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Navigation;
namespace Metro.Dashboard;
public partial class MainWindow : Window
{
    private int selectedTab = 0;

    private TextBlock[] navigationTabs = Array.Empty<TextBlock>();
    public MainWindow()
    {
        InitializeComponent();
        
        navigationTabs = new TextBlock[]
        {
            HomeTab,
            SocialTab,
            GamesTab,
            MoviesTab,
            MusicTab,
            AppsTab,
            SettingsTab,
        };

        PreviewKeyDown += HandleNavigationInput;
        UpdateNavigationColors();
    }

    private void HandleNavigationInput(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Right && selectedTab < navigationTabs.Length - 1)
        {
            selectedTab++;
        }
        else if (e.Key == Key.Left && selectedTab > 0)
        {
            selectedTab--;
        }

        UpdateNavigationColors();
    }

    private void UpdateNavigationColors()
    {
        for (int i = 0; i < navigationTabs.Length; i++)
        {
            if (i == selectedTab)
            {
                navigationTabs[i].Foreground = (Brush)FindResource("MetroForegroundBrush");
            }
            else
            {
                navigationTabs[i].Foreground = (Brush)FindResource("MetroSecondaryBrush");
            }
        }
    }
}
