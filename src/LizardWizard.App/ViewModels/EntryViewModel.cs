using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LizardWizard.App.Services;

namespace LizardWizard.App.ViewModels
{
    public partial class EntryViewModel : ObservableObject
    {
        public bool IsOnlineAvailable { get; } = false;

        public bool IsOnlineComingSoon => !IsOnlineAvailable;

        private readonly INavigationService _navigation;

        public EntryViewModel(INavigationService Navigation)
        {
            _navigation = Navigation;
        }

        [RelayCommand(CanExecute = nameof(IsOnlineAvailable))]
        private void TrackOnline()
        {

        }

        [RelayCommand]
        private async Task GoOfflineAsync() 
        {
            await _navigation.GoToAsync(EScreen.CalendarScreen);
        }

    }
}
