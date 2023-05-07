using diplomWeathy.Classes;
using diplomWeathy.Local;
using System.Globalization;

namespace diplomWeathy;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
        InitializeComponent();
        this.Appearing += MainPage_Appearing;
        WeatherData.JsonData = WeatherData.GetJsonData();

        UpdateInfo();
	}

    private void MainPage_Appearing(object sender, EventArgs e)
    {
		UpdateInfo();
    }

	public void ThemeUpdate()
	{
        Shell.SetBackgroundColor(Shell.Current, AppSettings.BackColor);
        Shell.SetTitleColor(Shell.Current, AppSettings.ForeColor);
        Shell.SetForegroundColor(Shell.Current, AppSettings.ForeColor);
        Shell.SetTabBarTitleColor(Shell.Current, AppSettings.BackColor);
        Shell.SetTabBarUnselectedColor(Shell.Current, AppSettings.ForeColor);
    }

    public void LanguageUpdate()
	{
		btnLanguageChange.Text = Lang.LangCode;
		lblDay.Text = Lang.Day;
		lblTemperatureMax.Text = Lang.Max;
		lblTemperatureMin.Text = Lang.Min;
		lblLastUpdate.Text = $"{Lang.LastUpdate}: {AppSettings.LastUpdate.ToString("HH:mm")}";
		WeatherUpdate();
		DaysUpdate();
	}
	public void WeatherUpdate()
	{
		Weather weather = Weather.GetCurrent();

		lblRegion.Text = $"{weather.Country}";
		lblCity.Text = weather.City;
		lblLocalTime.Text = weather.LocalTime.ToString("HH:mm");
		lblTemperature.Text = weather.Temp_C.ToString() + "°C";
		lblWeatherImage.Source = weather.Icon;
		lblCondition.Text = weather.Condition;
		lblWindSpeed.Text = weather.Wind_Kph.ToString() + " " + Lang.Km_H;
		lblWindDegree.Text = weather.WindDegree.ToString() + '°';
		lblFeelsLike_C.Text = $"{Lang.FeelsLike} {weather.FeelsLike_C}°C";
		lblAir_CO.Text = weather.air_co.ToString();
		lblAir_NO2.Text = weather.air_no2.ToString();
		lblAir_O3.Text = weather.air_o3.ToString();
		lblAir_SO2.Text = weather.air_so2.ToString();
		lblAir_PM2_5.Text = weather.air_pm2_5.ToString();
		lblAir_PM10.Text = weather.air_pm10.ToString();
		lblAir_EPA.Text = weather.air_us_epa_index.ToString();
		lblAir_Defra.Text = weather.air_gb_defra_index.ToString();
	}

	public void HoursUpdate()
	{
		List<HourData> hours = Weather.GetHours();

		pnlHours.Children.Clear();
		for (int a = 0; a < hours.Count; a++)
		{
			if (hours[a].Time > DateTime.Now)
			{
				VerticalStackLayout vert = new VerticalStackLayout();
				vert.Margin = new Thickness(10, 0, 10, 0);
				vert.Spacing = 10;

				Label time = new Label();
				time.HorizontalTextAlignment = TextAlignment.Center;
				time.Text = $"{hours[a].Time.Hour.ToString("00")}:{hours[a].Time.Minute.ToString("00")}";
				vert.Children.Add(time);

				Image image = new Image();
				image.Source = hours[a].Icon;
				image.HorizontalOptions = LayoutOptions.Center;
				image.HeightRequest = 32;
				vert.Children.Add(image);

				Label temperature = new Label();
				temperature.HorizontalTextAlignment = TextAlignment.Center;
				temperature.Text = hours[a].Temperature.ToString() + "°C";
				vert.Children.Add(temperature);

				pnlHours.Children.Add(vert);
			}
		}
	}

    public void DaysUpdate()
    {
        List<DayData> days = Weather.GetDays();

        pnlDays.Children.Clear();
        for (int a = 0; a < days.Count; a++)
        {
			Grid grid = new Grid();
			grid.ColumnDefinitions.Add(new ColumnDefinition());
			grid.ColumnDefinitions.Add(new ColumnDefinition());
			grid.ColumnDefinitions.Add(new ColumnDefinition());
			grid.ColumnDefinitions.Add(new ColumnDefinition());
			grid.ColumnDefinitions.Add(new ColumnDefinition());

			Label date = new Label();
			date.Text = $"{days[a].Time.Day.ToString("00")}/{days[a].Time.Month.ToString("00")}";
			date.HorizontalTextAlignment = TextAlignment.Center;
			date.VerticalTextAlignment = TextAlignment.Center;
			grid.Children.Add(date);
			grid.SetColumn(grid, 0);

            Label DayOfWeek = new Label();
            DayOfWeek.Text = $"{days[a].Time.ToString("ddd", CultureInfo.CurrentCulture)}";
            //DayOfWeek.Text = $"{CultureInfo.CurrentCulture.DateTimeFormat.GetDayName(days[a].Time.DayOfWeek)}";
            DayOfWeek.HorizontalTextAlignment = TextAlignment.Center;
            DayOfWeek.VerticalTextAlignment = TextAlignment.Center;
            grid.Children.Add(DayOfWeek);
            grid.SetColumn(DayOfWeek, 1);

            Image icon = new Image();
			icon.Source = days[a].Icon;
			icon.HeightRequest = 32;
			icon.HorizontalOptions = LayoutOptions.Center;
			grid.Children.Add(icon);
			grid.SetColumn(icon, 2);

			Label max = new Label();
			max.Text = days[a].Temperature_Max.ToString() + "°C";
			max.HorizontalTextAlignment = TextAlignment.End;
			max.VerticalTextAlignment = TextAlignment.Center;
			grid.Children.Add(max);
			grid.SetColumn(max, 3);

			Label min = new Label();
			min.Text = days[a].Temperature_Min.ToString() + "°C";
			min.HorizontalTextAlignment = TextAlignment.Center;
			min.VerticalTextAlignment = TextAlignment.Center;
			grid.Children.Add(min);
			grid.SetColumn(min, 4);

			pnlDays.Children.Add(grid);
        }
    }

    private void ImageButton_Clicked(object sender, EventArgs e)
    {
		UpdateInfo();
    }

	public void UpdateInfo()
	{
        WeatherUpdate();
        HoursUpdate();
        DaysUpdate();
		AppSettings.LastUpdate = DateTime.Now;
        LanguageUpdate();
	}

    private void btnLanguageChange_Clicked(object sender, EventArgs e)
    {
        AppSettings.SetNextLanguage();
        LanguageUpdate();
    }
	
	pageSelectCity pageSelectCity = new pageSelectCity();

    private async void btnSelectCity_Clicked(object sender, EventArgs e)
    {
	 	await Navigation.PushAsync(pageSelectCity);
    }
}

