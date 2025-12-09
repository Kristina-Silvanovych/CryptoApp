using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoApp.ViewModels
{
    public class SettingsViewModel : BaseViewModel
    {
        private bool _isDarkTheme;
        public bool IsDarkTheme
        {
            get => _isDarkTheme;
            set => Set(ref _isDarkTheme, value);
        }

        private string _language = "en";
        public string Language
        {
            get => _language;
            set => Set(ref _language, value);
        }
    }
}
