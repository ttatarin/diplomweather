using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Net;

namespace diplomWeathy.Classes
{
    public class AppSettings
    {
        public enum Languages
        {
            Kazakh,
            English,
            Russian
        }

        public static Color BackColor = Color.FromHex("#2A4874");
        public static Color ForeColor = Colors.White;

        public static DateTime LastUpdate;

        private static Languages _AppLanguage;
        public static Languages AppLanguage
        {
            get
            {
                return _AppLanguage;
            }
            set
            {
                _AppLanguage = value;
                SecureStorage.Default.SetAsync("AppLanguage", ((int)AppLanguage).ToString());
                CultureUpdate();
            }
        }

        public static void SetNextLanguage()
        {
            int curLang = (int)AppLanguage;
            if (curLang == Enum.GetValues(typeof(Languages)).Length - 1)
                curLang = 0;
            else
                curLang++;
            AppLanguage = (Languages)curLang;
            CultureUpdate();
        }

        private static void CultureUpdate()
        {
            switch (_AppLanguage)
            {
                case Languages.Kazakh:
                    {
                        Thread.CurrentThread.CurrentCulture = new CultureInfo("kk-KZ");
                        Thread.CurrentThread.CurrentUICulture = new CultureInfo("kk-KZ");
                    }; break;
                case Languages.English:
                    {
                        Thread.CurrentThread.CurrentCulture = new CultureInfo("en-EN");
                        Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-EN");
                    }; break;
                case Languages.Russian:
                    {
                        Thread.CurrentThread.CurrentCulture = new CultureInfo("ru-RU");
                        Thread.CurrentThread.CurrentUICulture = new CultureInfo("ru-RU");
                    }; break;
                default: break;
            }
        }

        public static string GetPublicIP()
        {
            using var client = new WebClient();
            string answer = client.DownloadString("https://api.ipify.org/?format=json");
            var data = (JObject)JsonConvert.DeserializeObject(answer);
            return data["ip"].Value<string>();
        }

        public static Dictionary<string, string> ConditionTranslateKaz = new Dictionary<string, string> { };
    }
}
