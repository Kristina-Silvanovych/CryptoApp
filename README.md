CryptoApp is a WPF application built in C# using the MVVM architecture that allows users to view various information about cryptocurrencies. The main page of the application displays the top 10 cryptocurrencies by 
popularity on the market, retrieved from the CoinGecko API. For each coin, the user can see its name, symbol, current price, and 24-hour price change. Clicking on a coin opens the coin details page, showing the 
coin’s image, price, price change, a chart (implemented using OxyPlot), description, and a back button to return to the main page. The application also includes a search feature to find coins by name or symbol and 
a currency converter that allows converting one cryptocurrency into another. For the converter to work correctly, official CoinGecko IDs must be used (for example, bitcoin, ethereum, tether). Users can switch the
application theme between light and dark modes and choose the interface language (English or Ukrainian). Settings are saved locally via Properties.Settings and applied on the next application launch. Currently, 
there is an issue with language switching is that it does not update on all pages, so this feature is still under development.
The project architecture follows the MVVM pattern. Page logic is implemented in ViewModels, while Views contain XAML with bindings to the ViewModels. Services handle HTTP requests (HttpService) and retrieve data from 
the CoinGecko API (CoinGeckoService). Navigation between pages is managed by NavigationService, and global application settings are encapsulated in AppSettings. The project uses the standard HttpClient for API requests
without any third-party libraries. OxyPlot is used for chart visualization. Resource dictionaries (en.xaml and uk.xaml) provide interface localization.
