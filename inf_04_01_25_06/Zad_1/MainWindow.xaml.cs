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

namespace Zad_1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private byte r = 255;
        private byte g = 255;
        private byte b = 255;

        private void SetRGB()
        {
            rect1.Fill = new SolidColorBrush(Color.FromRgb(r, g, b));
        }

        private void DownloadRGB()
        {
            rect2.Background = new SolidColorBrush(Color.FromRgb(r, g, b));
            rect2.Content = string.Format("{0}, {1}, {2}", r, g, b);
        }

        public MainWindow()
        {
            InitializeComponent();
        }

        private void slider_R_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            r = (byte)e.NewValue;
            value_R.Content = (byte)e.NewValue;
            SetRGB();
        }

        private void slider_G_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            g = (byte)e.NewValue;
            value_G.Content = (byte)e.NewValue;
            SetRGB();
        }

        private void slider_B_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            b = (byte)e.NewValue;
            value_B.Content = (byte)e.NewValue;
            SetRGB();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            DownloadRGB();
        }
    }
}