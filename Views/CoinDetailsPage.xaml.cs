using CryptoApp.Helpers.Interfaces;
using CryptoApp.Services;
using CryptoApp.Services.Interfaces;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CryptoApp.Views
{
    /// <summary>
    /// Interaction logic for CoinDetailsPage.xaml
    /// </summary>
    public partial class CoinDetailsPage : Page
    {
        public CoinDetailsPage(string coinId, ICryptoService cryptoService, INavigationService navigationService)
        {
            InitializeComponent();
            DataContext = new CoinDetailsViewModel(cryptoService, navigationService, coinId);
        }
    }
}
