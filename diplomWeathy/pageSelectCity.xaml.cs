using diplomWeathy.Classes;
using diplomWeathy.Local;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;

namespace diplomWeathy;

public partial class pageSelectCity : ContentPage
{
	public pageSelectCity()
	{
		InitializeComponent();

        LanguageUpdate();
        CitiesUpdate();
        //this.Appearing += PageSelectCity_Appearing;
	}

    private void PageSelectCity_Appearing(object sender, EventArgs e)
    {
        LanguageUpdate();
        CitiesUpdate();
    }

    public static string[] Cities = { "Aktau", "Aktobe", "Almaty", "Arkalyk", "Astana", "Atyrau", "Baikonur", "Balqash", "Ekibastuz", "Janaozen", "Jezkazgan", "Karaganda", "Kentau", "Kokshetau", "Kostanay", "Kyzylorda", "Oral", "Oskemen", "Pavlodar", "Petropavl", "Ridder", "Saran", "Satpayev", "Schuchinsk", "Semey", "Shakhtinsk", "Shymkent", "Stepnogorsk", "Taldykorgan", "Taraz", "Temirtau", "Turkistan" };

    private void LanguageUpdate()
    {
        this.Title = Lang.SelectCity;
    }

    public void CitiesUpdate()
    {
        pnlCities.Children.Clear();
        foreach (var city in Cities)
        {
            Border border = new Border();
            border.StrokeShape = new RoundRectangle() { CornerRadius = 5 };
            border.Margin = new Thickness(10, 10, 10, 0);
            border.StrokeThickness = 0;

            Shadow shadow = new Shadow();
            shadow.Brush = Brush.Black;
            shadow.Radius = 15;
            shadow.Offset = new Point(-5, 5);
            border.Shadow = shadow;

            Button button = new Button();
            button.BackgroundColor = Color.FromHex("#345D89");
            button.Text = city;
            button.FontSize = 18;
            button.Padding = new Thickness(0, 15);
            button.Clicked += Button_Clicked;

            border.Content = button;

            pnlCities.Children.Add(border);
        }
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        Button button = sender as Button;
        WeatherData.JsonData = WeatherData.GetJsonData(button.Text);

        Navigation.RemovePage(this);
    }
}