using CryptoApp.Services;
using CryptoApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using CryptoApp.Helpers;
using CryptoApp.Helpers.Interfaces;

namespace CryptoApp.Views
{
    /// <summary>
    /// Interaction logic for TopCoinsPage.xaml
    /// </summary>
    public partial class TopCoinsPage : Page
    {
        public TopCoinsPage(INavigationService navigationService)
        {
            InitializeComponent();

            var httpService = new HttpService();
            var cryptoService = new CoinGeckoService(httpService);

            DataContext = new TopCoinsViewModel(cryptoService, navigationService);
        }
    }
}