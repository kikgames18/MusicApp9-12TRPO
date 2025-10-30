using System.Windows;
using MusicApp.Modules;

namespace MusicApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenMusicPlayer(object sender, RoutedEventArgs e)
        {
            ModuleSelectionGrid.Visibility = Visibility.Collapsed;
            ModuleFrame.Visibility = Visibility.Visible;
            ModuleFrame.Navigate(new MusicPlayerPage(this));
        }

        public void ShowModuleSelection()
        {
            ModuleFrame.Visibility = Visibility.Collapsed;
            ModuleSelectionGrid.Visibility = Visibility.Visible;
            ModuleFrame.Content = null;
        }
    }
}
