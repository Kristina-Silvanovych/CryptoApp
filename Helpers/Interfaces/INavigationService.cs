using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace CryptoApp.Helpers.Interfaces
{
    public interface INavigationService
    {
        void Navigate(Page page);
        void GoBack();
    }
}
