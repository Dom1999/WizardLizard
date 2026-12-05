using LizardWizard.App.ViewModels;

namespace LizardWizard.App.Views
{
    public partial class EntryPage : ContentPage
    {
        public EntryPage(EntryViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}


