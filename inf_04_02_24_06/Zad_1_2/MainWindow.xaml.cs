using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace MojeDźwięki__Wykonał_Adam_P
{
    public partial class MainWindow : Window
    {
        private List<Album> albums = new List<Album>();
        private int currentIndex = 0;

        public MainWindow()
        {
            InitializeComponent();

            button.Click += Button_Click_Left;
            button2.Click += Button_Click_Right;
            button1.Click += Button_Click_Download;

            LoadAlbums(ResolveRelativeToProject("Data.txt"));
            if (albums.Count > 0)
            {
                currentIndex = 0;
                DisplayCurrent();
            }
            else
            {
                MessageBox.Show("Brak albumów w pliku Data.txt", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private string ResolveRelativeToProject(string relativeFileName)
        {
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            string candidate = Path.Combine(exeDir, relativeFileName);
            if (File.Exists(candidate)) return candidate;

            string dir = exeDir;
            for (int i = 0; i < 6; i++)
            {
                dir = Directory.GetParent(dir)?.FullName;
                if (dir == null) break;
                candidate = Path.Combine(dir, relativeFileName);
                if (File.Exists(candidate)) return candidate;
            }

            return Path.Combine(exeDir, relativeFileName);
        }

        private void LoadAlbums(string path)
        {
            if (!File.Exists(path))
            {
                MessageBox.Show($"Plik nie istnieje: {path}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var lines = File.ReadAllLines(path)
                            .Select(l => l.Trim())
                            .Where(l => l.Length > 0)
                            .ToList();

            albums.Clear();

            for (int i = 0; i + 4 < lines.Count; i += 5)
            {
                try
                {
                    var a = new Album
                    {
                        Artist = lines[i],
                        Title = lines[i + 1].Trim('"'),
                        SongsNumber = int.Parse(lines[i + 2]),
                        Year = int.Parse(lines[i + 3]),
                        Downloads = long.Parse(lines[i + 4])
                    };
                    albums.Add(a);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Błąd parsowania albumu zaczynającego się od linii {i}: {ex.Message}");
                }
            }
        }

        private void DisplayCurrent()
        {
            if (albums.Count == 0) return;

            var a = albums[currentIndex];

            label.Content = a.Artist;
            label1.Content = $"\"{a.Title}\"";
            label2.Content = $"Tracks: {a.SongsNumber}";
            label3.Content = $"Year: {a.Year}";
            label4.Content = $"Downloads: {a.Downloads}";
        }

        private void Button_Click_Left(object sender, RoutedEventArgs e)
        {
            if (albums.Count == 0) return;
            currentIndex--;
            if (currentIndex < 0) currentIndex = albums.Count - 1;
            DisplayCurrent();
        }

        private void Button_Click_Right(object sender, RoutedEventArgs e)
        {
            if (albums.Count == 0) return;
            currentIndex++;
            if (currentIndex >= albums.Count) currentIndex = 0;
            DisplayCurrent();
        }

        private void Button_Click_Download(object sender, RoutedEventArgs e)
        {
            if (albums.Count == 0) return;
            albums[currentIndex].Downloads++;
            DisplayCurrent();
        }
    }

    public class Album
    {
        public string Artist { get; set; }
        public string Title { get; set; }
        public int SongsNumber { get; set; }
        public int Year { get; set; }
        public long Downloads { get; set; }
    }
}
