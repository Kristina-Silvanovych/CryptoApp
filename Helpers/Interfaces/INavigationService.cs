using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoApp.Helpers.Interfaces
{
    public interface INavigationService
    {
        void Navigate(Type pageType, object parameter = null);
        void GoBack();
    }
}
