using System.Windows;

namespace osdokurs68
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // DataContext устанавливается в XAML через <Window.DataContext>
            // или будет установлен через DI-контейнер, если ты его используешь.
        }
    }
}