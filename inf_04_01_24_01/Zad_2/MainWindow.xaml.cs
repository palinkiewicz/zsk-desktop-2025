using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Zad_2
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

        private void textBox_LostFocus(object sender, RoutedEventArgs e)
        {
            try
            {
                image.Source = new BitmapImage(new Uri(textBox.Text + "-zdjecie.jpg", UriKind.Relative));
                image1.Source = new BitmapImage(new Uri(textBox.Text + "-odcisk.jpg", UriKind.Relative));
            }
            catch
            {
                image.Source = null;
                image1.Source = null;
            }
        }

        private void button_Click(object sender, RoutedEventArgs e)
        {
            string imie = textBox1.Text;
            string nazwisko = textBox2.Text;
            string kolorOczu;

            if (radioButton.IsChecked == true)
            {
                kolorOczu = "niebieskie";
            }
            else if (radioButton2.IsChecked == true)
            {
                kolorOczu = "zielone";
            }
            else
            {
                kolorOczu = "piwne";
            }

            if (imie == "" || nazwisko == "")
            {
                MessageBox.Show("Wprowadź dane");
            }
            else
            {
                string komunikat = $"{imie} {nazwisko} kolor oczu {kolorOczu}";
                MessageBox.Show(komunikat, "Dane wprowadzone");
            }
        }
    }
}