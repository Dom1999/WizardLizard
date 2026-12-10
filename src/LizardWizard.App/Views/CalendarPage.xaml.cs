using LizardWizard.App.ViewModels;

namespace LizardWizard.App.Views;

public partial class CalendarPage : ContentPage
{
	public CalendarPage(CalendarViewModel viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}