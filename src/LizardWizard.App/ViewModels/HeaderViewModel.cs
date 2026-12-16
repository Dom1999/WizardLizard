using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LizardWizard.App.Services;

namespace LizardWizard.App.ViewModels
{
    public partial class HeaderViewModel : ObservableObject
    {
        public ReptileListViewModel ReptileList { get; }

        public HeaderViewModel(ReptileListViewModel ReptileList)
        {
            this.ReptileList = ReptileList;
        }
    }
}
