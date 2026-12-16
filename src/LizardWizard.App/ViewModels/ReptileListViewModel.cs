using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace LizardWizard.App.ViewModels
{
    public partial class ReptileListViewModel : ObservableObject
    {

        [ObservableProperty]
        public partial bool IsOpen { get; private set; } = false;


        public ReptileListViewModel() {
        }

        public bool TryClose()
        {
            if (!IsOpen)
            {
                return false;
            }

            IsOpen = false;
            return true;
        }

        [RelayCommand]
        private void ToggleList()
        {
            IsOpen = !IsOpen;
        }

        [RelayCommand]
        private Task AddReptileAsync()
        {
            return Task.CompletedTask;
        }
    }
}
