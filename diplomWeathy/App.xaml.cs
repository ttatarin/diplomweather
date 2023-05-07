using diplomWeathy.Classes;

namespace diplomWeathy;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
        if (SecureStorage.Default.GetAsync("AppLanguage").Result != null)
            AppSettings.AppLanguage = (AppSettings.Languages)int.Parse(SecureStorage.Default.GetAsync("AppLanguage").Result);
        else
            AppSettings.AppLanguage = AppSettings.Languages.English;

        MainPage = new AppShell();
	}
}
