using Rcvm.Views;

namespace Rcvm;

public partial class AppShell : Shell
{
    public Dictionary<string, Type> Routes { get; private set; } = new Dictionary<string, Type>();
    public AppShell()
	{
		InitializeComponent();
        RegisterRoutes();
        BindingContext = this;
    }

    void RegisterRoutes()
    {
        Routes.Add(nameof(MainPage), typeof(MainPage));
        Routes.Add(nameof(ThemeSettingsPage), typeof(ThemeSettingsPage));
        Routes.Add(nameof(ControlsOverviewPage), typeof(ControlsOverviewPage));
        Routes.Add(nameof(FontIconsPage), typeof(FontIconsPage));
        Routes.Add(nameof(AboutPage), typeof(AboutPage));
        Routes.Add(nameof(PrivacyPolicyPage), typeof(PrivacyPolicyPage));
        Routes.Add(nameof(TestPage), typeof(TestPage));

        foreach (var item in Routes)
        {
            Routing.RegisterRoute(item.Key, item.Value);
        }
    }
}