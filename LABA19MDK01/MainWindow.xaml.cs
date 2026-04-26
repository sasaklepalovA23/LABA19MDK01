using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace LABA19MDK01
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click_Segment(object sender, RoutedEventArgs e)
        {
            SegmentWindow segmentWindow = new SegmentWindow();
            segmentWindow.Show();
        }

        private void Button_Click_Horizontal(object sender, RoutedEventArgs e)
        {
            HorizontalWindow horizontalWindow = new HorizontalWindow();
            horizontalWindow.Show();
        }

        private void Button_Click_Vertical(object sender, RoutedEventArgs e)
        {
            VerticalWindow verticalWindow = new VerticalWindow();
            verticalWindow.Show();
        }

        private void Button_Click_Cubik(object sender, RoutedEventArgs e)
        {
            CubikWindow cubikWindow = new CubikWindow();
            cubikWindow.Show();
        }

        private void Button_Click_Cvadratiznaya(object sender, RoutedEventArgs e)
        {
            CvadratiznayaWindow cvadratiznayaWindow = new CvadratiznayaWindow();
            cvadratiznayaWindow.Show();
        }

        private void Button_Click_Cubik2(object sender, RoutedEventArgs e)
        {
            Cubik2Window cubik2Window = new Cubik2Window();
            cubik2Window.Show();
        }

        private void Button_Click_Cvadratiznaya2(object sender, RoutedEventArgs e)
        {
            Cvadratiznaya2Window cvadratiznaya2Window = new Cvadratiznaya2Window();
            cvadratiznaya2Window.Show();
        }

        private void Button_Click_Running(object sender, RoutedEventArgs e)
        {
            RunningWindow runningWindow = new RunningWindow();
            runningWindow.Show();
        }

        private void Button_Click_ProverkaANIMAZII(object sender, RoutedEventArgs e)
        {
            ProverkaANIMAZIIWindow proverkaANIMAZIIWindow = new ProverkaANIMAZIIWindow();
            proverkaANIMAZIIWindow.Show();
        }

        private void Button_Click_KaryselTovarov(object sender, RoutedEventArgs e)
        {
            KaryselTovarovWindow karyselTovarovWindow = new KaryselTovarovWindow();
            karyselTovarovWindow.Show();
        }
    }
}