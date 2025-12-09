using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using CryptoApp.Helpers.Interfaces;

namespace CryptoApp.Helpers
{
    public class NavigationService : INavigationService
    {
        private readonly Frame _frame;

        public NavigationService(Frame frame)
        {
            _frame = frame;
        }


        public void Navigate(Type pageType, object parameter = null)
        {
            _frame.Navigate(Activator.CreateInstance(pageType), parameter);
        }

        public void GoBack()
        {
            if (_frame.CanGoBack)
                _frame.GoBack();
        }
    }
}
