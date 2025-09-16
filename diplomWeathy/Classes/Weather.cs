using diplomWeathy.Local;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;

namespace diplomWeathy.Classes
{
    public class Weather
    {
        public string City;
        public string Country;
        public string Region;
        public DateTime LocalTime;
        public DateTime LastUpdate;
        public float Temp_C;
        public float Temp_F;
        public bool IsDay;

        public int ConditionCode;
        public string Condition
        {
            get
            {
                return Lang.ResourceManager.GetString($"{ConditionCode}");
            }
        }
        public string Icon;
        public float Wind_Kph;
        public float Wind_Mph;
        public float WindDegree;
        public string WindDirection;
        public float Cloud;
        public float FeelsLike_C;
        public float FeelsLike_F;
        public float air_co;
        public float air_no2;
        public float air_o3;
        public float air_so2;
        public float air_pm2_5;
        public float air_pm10;
        public int air_us_epa_index;
        public int air_gb_defra_index;


        public static List<HourData> GetHours()
        {
            List<HourData> res = new List<HourData>();
            HourData hour;

            for (int a = 0; a < 24; a++)
            {
                hour = new HourData();
                hour.Temperature = Math.Round(double.Parse(WeatherData.JsonData["forecast"]["forecastday"][0]["hour"][a]["temp_c"].ToString()), 0);
                hour.Icon = "https:" + WeatherData.JsonData["forecast"]["forecastday"][0]["hour"][a]["condition"]["icon"].ToString();
                hour.Time = DateTime.Parse(WeatherData.JsonData["forecast"]["forecastday"][0]["hour"][a]["time"].ToString());
                res.Add(hour);
            }

            return res;
        }

        public static List<DayData> GetDays()
        {
            List<DayData> res = new List<DayData>();
            DayData day;

            var forecastDays = WeatherData.JsonData["forecast"]["forecastday"] as JArray;
            if (forecastDays == null || forecastDays.Count == 0)
            {
                Console.WriteLine("Ошибка: forecastday отсутствует или пуст.");
                return res;
            }

            int daysCount = Math.Min(10, forecastDays.Count);

            for (int a = 0; a < daysCount; a++)
            {
                day = new DayData();
                day.Temperature_Max = Math.Round(double.Parse(WeatherData.JsonData["forecast"]["forecastday"][a]["day"]["maxtemp_c"].ToString()), 0);
                day.Temperature_Min = Math.Round(double.Parse(WeatherData.JsonData["forecast"]["forecastday"][a]["day"]["mintemp_c"].ToString()), 0);
                day.Icon = "https:" + WeatherData.JsonData["forecast"]["forecastday"][a]["day"]["condition"]["icon"].ToString();
                day.Time = DateTime.Parse(WeatherData.JsonData["forecast"]["forecastday"][a]["date"].ToString());
                res.Add(day);
            }

            return res;
        }

        public static Weather GetCurrent()
        {
            Weather current = new Weather();

            current.City = WeatherData.JsonData["location"]["name"].Value<string>();
            current.Region = WeatherData.JsonData["location"]["region"].Value<string>();
            current.Country = WeatherData.JsonData["location"]["country"].Value<string>();
            current.LocalTime = DateTime.Parse(WeatherData.JsonData["location"]["localtime"].Value<string>());

            current.LastUpdate = DateTime.Parse(WeatherData.JsonData["current"]["last_updated"].Value<string>());
            current.Temp_C = WeatherData.JsonData["current"]["temp_c"].Value<float>();
            current.Temp_F = WeatherData.JsonData["current"]["temp_f"].Value<float>();
            current.IsDay = WeatherData.JsonData["current"]["is_day"].Value<bool>();
            current.ConditionCode = WeatherData.JsonData["current"]["condition"]["code"].Value<int>();
            current.Icon = "https:" + WeatherData.JsonData["current"]["condition"]["icon"].Value<string>();
            current.Wind_Kph = WeatherData.JsonData["current"]["wind_kph"].Value<float>();
            current.Wind_Mph = WeatherData.JsonData["current"]["wind_mph"].Value<float>();
            current.WindDegree = WeatherData.JsonData["current"]["wind_degree"].Value<float>();
            current.WindDirection = WeatherData.JsonData["current"]["wind_dir"].Value<string>();
            current.Cloud = WeatherData.JsonData["current"]["cloud"].Value<float>();
            current.FeelsLike_C = WeatherData.JsonData["current"]["feelslike_c"].Value<float>();
            current.FeelsLike_F = WeatherData.JsonData["current"]["feelslike_f"].Value<float>();
            current.air_co = WeatherData.JsonData["current"]["air_quality"]["co"].Value<float>();
            current.air_no2 = WeatherData.JsonData["current"]["air_quality"]["no2"].Value<float>();
            current.air_o3 = WeatherData.JsonData["current"]["air_quality"]["o3"].Value<float>();
            current.air_so2 = WeatherData.JsonData["current"]["air_quality"]["so2"].Value<float>();
            current.air_pm2_5 = WeatherData.JsonData["current"]["air_quality"]["pm2_5"].Value<float>();
            current.air_pm10 = WeatherData.JsonData["current"]["air_quality"]["pm10"].Value<float>();
            current.air_us_epa_index = WeatherData.JsonData["current"]["air_quality"]["us-epa-index"].Value<int>();
            current.air_gb_defra_index = WeatherData.JsonData["current"]["air_quality"]["gb-defra-index"].Value<int>();


            return current;
        }
    }
}
