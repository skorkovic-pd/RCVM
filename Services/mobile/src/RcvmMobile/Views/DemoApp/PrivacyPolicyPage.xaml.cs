using Rcvm.ViewModels;

namespace Rcvm.Views;
public partial class PrivacyPolicyPage : ContentPage
{
	
	public PrivacyPolicyPage()
	{
		InitializeComponent();
        BindingContext = new PrivacyPolicyViewModel();
    }
}

