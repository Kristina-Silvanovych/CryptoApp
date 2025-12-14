using CryptoApp.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoApp.Helpers
{
    public static class AppSettings
    {
        public static bool IsDarkTheme
        {
            get => Settings.Default.IsDarkTheme;
            set
            {
                Settings.Default.IsDarkTheme = value;
                Settings.Default.Save();
            }
        }

        public static string Language
        {
            get => Settings.Default.Language;
            set
            {
                Settings.Default.Language = value;
                Settings.Default.Save();
            }
        }

    }
}
