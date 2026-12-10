namespace LizardWizard.App.Services
{
    public class ShellNavigationService : INavigationService
    {
        public async Task GoToAsync(EScreen Screen)
        {
            await Shell.Current.GoToAsync(ScreenRoute.GetAddress(Screen));
        }
    }
}
