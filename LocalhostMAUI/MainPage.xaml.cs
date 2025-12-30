
using System.Threading.Tasks;

namespace LocalhostMAUI
{
    public partial class MainPage : ContentPage
    {
        

        public MainPage()
        {
            InitializeComponent();
        }

       
        private async void OnCallApiBtnClicked(object sender, EventArgs e)
        {
            var httpClient = new HttpClient();
            var baseUrl = DeviceInfo.Platform == DevicePlatform.Android
                ? "http://10.0.2.2:5247"
                : "http://localhost:5247";
            var response= await httpClient.GetAsync($"{baseUrl}/WeatherForecast");

            var data= await response.Content.ReadAsStringAsync();
            apiResponse.Text = data;
        }

        private async void OnCallHttpsApiBtnClicked(object sender, EventArgs e)
        {

            var httpClient = new HttpClientService().GetPlatformSpecificHttpClient();
            var baseUrl = DeviceInfo.Platform == DevicePlatform.Android
                ? "https://10.0.2.2:7219"
                : "https://localhost:7219";
            var response = await httpClient.GetAsync($"{baseUrl}/WeatherForecast");

            var data = await response.Content.ReadAsStringAsync();
            apiResponse.Text = data;
        }
    }
}
