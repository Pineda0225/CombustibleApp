using CombustibleApp.ViewModels;

namespace CombustibleApp.Views;

public partial class CombustibleView : ContentPage
{
	public CombustibleView()
	{
		InitializeComponent();
        BindingContext = new CombustibleViewModel();
    }
}