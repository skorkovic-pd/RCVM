using Rcvm.ViewModels;

namespace Rcvm.Views;

public partial class AboutPage : BasePage
{
	public AboutPage()
	{
		InitializeComponent();
		BindingContext = new AboutViewModel();
	}
}