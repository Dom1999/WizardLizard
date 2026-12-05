using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace LizardWizard.App.ViewModels
{
    public partial class EntryViewModel : ObservableObject
    {
        public bool IsOnlineAvailable { get; } = false;

        public bool IsOnlineComingSoon => !IsOnlineAvailable;

        [RelayCommand(CanExecute = nameof(IsOnlineAvailable))]
        private void TrackOnline()
        {

        }
        [RelayCommand]
        private Task GoOfflineAsync() { return Task.CompletedTask; }

    }
}
