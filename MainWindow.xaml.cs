using CryptoApp.Views;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CryptoApp.Helpers;
using System.Windows.Shapes;
using CryptoApp.Services;

namespace CryptoApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {

            InitializeComponent();

            var httpService = new HttpService();
            var cryptoService = new CoinGeckoService(httpService);

            App.Navigation = new NavigationService(MainFrame);

            MainFrame.Navigate(new TopCoinsPage(cryptoService, App.Navigation));
        }
    }
}