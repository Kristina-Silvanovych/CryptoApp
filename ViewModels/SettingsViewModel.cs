using CommunityToolkit.Mvvm.Input;
using CryptoApp.Helpers;
using CryptoApp.Helpers.Interfaces;
using CryptoApp.Services.Interfaces;
using System;
using System.Windows;
using CommunityToolkit.Mvvm.Input;

namespace CryptoApp.ViewModels
{
    public class SettingsViewModel : BaseViewModel
    {
        private readonly ICryptoService _cryptoService;
        private readonly INavigationService _navigationService;

        public IRelayCommand GoBackCommand { get; }


        public SettingsViewModel(ICryptoService cryptoService, INavigationService navigationService)
        {
            _cryptoService = cryptoService;
            _navigationService = navigationService;

            GoBackCommand = new CommunityToolkit.Mvvm.Input.RelayCommand(() => _navigationService.GoBack());

            _isDarkTheme = AppSettings.IsDarkTheme;
            _language = AppSettings.Language;

            ApplyTheme();
            ApplyLanguage();
        }

        private bool _isDarkTheme;
        public bool IsDarkTheme
        {
            get => _isDarkTheme;
            set
            {
                if (Set(ref _isDarkTheme, value))
                {
                    AppSettings.IsDarkTheme = value; 
                    ApplyTheme();
                    OnPropertyChanged(nameof(ThemeLabel)); 
                }
            }
        }

        public string ThemeLabel => IsDarkTheme ? "Обрано темну тему" : "Обрано світлу тему";

        private string _language = "en";
        public string Language
        {
            get => _language;
            set
            {
                if (Set(ref _language, value))
                {
                    AppSettings.Language = value; 
                    ApplyLanguage();
                }
            }
        }
        private void ApplyTheme()
        {
            ReplaceDictionary("Themes/",
                IsDarkTheme ? "Themes/Dark.xaml" : "Themes/Light.xaml");
        }

        private void ApplyLanguage()
        {
            ReplaceDictionary("Languages/",
                $"Languages/{Language}.xaml");
        }

        private static void ReplaceDictionary(string prefix, string source)
        {
            var dictionaries = Application.Current.Resources.MergedDictionaries;

            var old = dictionaries
                .Where(d => d.Source != null &&
                            d.Source.OriginalString.StartsWith(prefix))
                .ToList();

            foreach (var d in old)
                dictionaries.Remove(d);

            dictionaries.Add(new ResourceDictionary
            {
                Source = new Uri(source, UriKind.Relative)
            });
        }
    }
}
