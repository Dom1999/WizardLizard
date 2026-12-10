namespace LizardWizard.App.Services
{
    public interface INavigationService
    {
        Task GoToAsync(EScreen Screen);
        //Task GoBackAsync();
    }
}
