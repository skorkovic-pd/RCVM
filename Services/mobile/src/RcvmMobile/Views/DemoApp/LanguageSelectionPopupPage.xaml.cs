using Rcvm.Controls;
using Rcvm.ViewModels;

namespace Rcvm.Views;

public partial class LanguageSelectionPopupPage : BasePopupPage
{
    public LanguageSelectionPopupPage()
    {
		InitializeComponent();
        BindingContext = new LanguageSelectionPopupViewModel();
    }
}