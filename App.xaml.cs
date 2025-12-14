using CryptoApp.Helpers.Interfaces;
using System.Configuration;
using System.Data;
using System.Windows;

namespace CryptoApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static INavigationService Navigation { get; set; }
    }

}
