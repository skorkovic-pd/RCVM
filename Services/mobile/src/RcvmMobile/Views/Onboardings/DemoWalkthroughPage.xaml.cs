
using Rcvm.ViewModels.Onboardings;

namespace Rcvm.Views.Onboardings;

public partial class DemoWalkthroughPage : ContentPage
{
	public DemoWalkthroughPage()
	{
		InitializeComponent();
		BindingContext = new DemoWalkthroughViewModel(Navigation, this);

    }
}