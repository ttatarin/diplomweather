using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Globalization;
using System.Net;
using System.Text;

namespace diplomWeathy.Classes
{
    public class WeatherData
    {
        private static string Token = "d92ffbbe096b48638de130425230205";
        public static JObject JsonData = WeatherData.GetJsonData();

        public static JObject GetJsonData(string City)
        {
            StringBuilder url = new StringBuilder();
            url.Append($"http://api.weatherapi.com/v1/forecast.json");
            url.Append($"?key={Token}");
            url.Append($"&q={City}");
            url.Append($"&days=10");
            url.Append($"&aqi=yes");
            using WebClient client = new WebClient();
            string answer = client.DownloadString(url.ToString());
            return (JObject)JsonConvert.DeserializeObject(answer);
        }

        public static JObject GetJsonData()
        {
            StringBuilder url = new StringBuilder();
            url.Append($"http://api.weatherapi.com/v1/forecast.json");
            url.Append($"?key={Token}");
            url.Append($"&q={AppSettings.GetPublicIP()}");
            url.Append($"&days=10");
            url.Append($"&aqi=yes");
            using WebClient client = new WebClient();
            string answer = client.DownloadString(url.ToString());
            return (JObject)JsonConvert.DeserializeObject(answer);
        }
    }
}
