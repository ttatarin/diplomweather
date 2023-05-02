using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace diplomWeathy.Classes
{
    public class Weather
    {
        private static string Token = "d92ffbbe096b48638de130425230205";

        public string City;
        public string Country;
        public string Region;
        public DateTime LocalTime;
        public DateTime LastUpdate;
        public float Temp_C;
        public float Temp_F;
        public bool IsDay;
        public string Condition;
        public string Icon;
        public float Wind_Kph;
        public float Wind_Mph;
        public float WindDegree;
        public string WindDirection;
        public float Cloud;
        public float FeelsLike_C;
        public float FeelsLike_F;

        public static async Task<Weather> GetCurrent(string City)
        {

            Weather current = new Weather();

            using var client = new HttpClient();
            string answer = await client.GetStringAsync($"http://api.weatherapi.com/v1/current.json?key={Token}&q={City}&aqi=no");
            var data = (JObject)JsonConvert.DeserializeObject(answer);

            GetInCurrent(current, data);
            current.LastUpdate = DateTime.Parse(data["current"]["last_updated"].Value<string>());
            current.Temp_C = data["current"]["temp_c"].Value<float>();
            current.Temp_F = data["current"]["temp_f"].Value<float>();
            current.IsDay = data["current"]["is_day"].Value<bool>();
            current.Condition = data["current"]["condition"]["text"].Value<string>();
            current.Icon = data["current"]["condition"]["icon"].Value<string>();
            current.Wind_Kph = data["current"]["wind_kph"].Value<float>();
            current.Wind_Mph = data["current"]["wind_mph"].Value<float>();
            current.WindDegree = data["current"]["wind_degree"].Value<float>();
            current.WindDirection = data["current"]["wind_dir"].Value<string>();
            current.Cloud = data["current"]["cloud"].Value<float>();
            current.FeelsLike_C = data["current"]["feelslike_c"].Value<float>();
            current.FeelsLike_F = data["current"]["feelslike_f"].Value<float>();

            return current;
        }

        public static void GetInCurrent(Weather current, JObject data)
        {
            current.City = data["location"]["name"].Value<string>();
            current.Region = data["location"]["region"].Value<string>();
            current.Country = data["location"]["country"].Value<string>();
            current.LocalTime = DateTime.Parse(data["location"]["localtime"].Value<string>());
        }
    }
}
