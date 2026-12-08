using System.Net.Http;
using System.Net.Http.Json;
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

namespace dartsozok
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly string url = "https://darts.sulla.hu/darts/";
        private HttpClient client = new HttpClient();
        List<Player> players = new List<Player>();
        public MainWindow()
        {
            InitializeComponent();
            loadPlayers();
        }

        private async void loadPlayers()
        {
            players = await client.GetFromJsonAsync<List<Player>>(url);
            dg.ItemsSource = players;
        }

        private void kivalasztas(object sender, SelectionChangedEventArgs e)
        {
            if (dg.SelectedItem is Player)
            {
                Player p = dg.SelectedItem as Player;
                img.Source = new BitmapImage(new Uri(p.image_url));
                nev.Content = p.name;
            }
        }

        private async void hozzaadas(object sender, RoutedEventArgs e)
        {
            try
            {
                Player p = new Player(-1, "Antal Máté", "2008-03-05", 1, "https://hu.wikipedia.org/wiki/Kezd%C5%91lap", "https://media.tenor.com/XcBhzswyUV0AAAAe/e.png");
                var t = await client.PostAsJsonAsync(url, p);
                loadPlayers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void törlés(object sender, RoutedEventArgs e)
        {
            if(dg.SelectedItem is Player)
            {
                Player p = dg.SelectedItem as Player;
                var t = client.DeleteAsync(url + p.id);
                loadPlayers();
            }
        }

        private void mentes(object sender, RoutedEventArgs e)
        {
            if (dg.SelectedItem is Player)
            {
                Player p = dg.SelectedItem as Player;
                p.world_ch_won = int.Parse(gyozelem.Text);
                var t = client.PutAsJsonAsync(url + p.id, p);
                loadPlayers();

            }
        }
    }
}