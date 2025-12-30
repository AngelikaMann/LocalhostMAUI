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
        }
    }
}
