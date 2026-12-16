using LizardWizard.App.ViewModels;

namespace LizardWizard.App.Views;

public partial class CalendarPage : ContentPage
{
    private readonly CalendarViewModel _viewModel;


    public CalendarPage(CalendarViewModel viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;

        this._viewModel = viewModel;
    }

    protected override bool OnBackButtonPressed()
    {
        return _viewModel.Header.ReptileList.TryClose() || base.OnBackButtonPressed();
    }
}