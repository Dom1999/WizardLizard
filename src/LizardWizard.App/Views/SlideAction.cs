namespace LizardWizard.App.Views;

public class SlideAction : TriggerAction<VisualElement>
{
    private const uint DURATION_MS = 500;

    public bool Open { get; set; }

    protected override async void Invoke(VisualElement panel)
    {
        double hiddenY = -((VisualElement)panel.Parent).Height;

        if (Open)
        {
            if (!panel.IsVisible)
            {
                panel.TranslationY = hiddenY;
                panel.IsVisible = true;
            }

            await panel.TranslateToAsync(0, 0, DURATION_MS, Easing.CubicOut);
        }
        else
        {
            bool wasInterrupted = await panel.TranslateToAsync(0, hiddenY, DURATION_MS, Easing.CubicIn);

            if (!wasInterrupted)
            {
                panel.IsVisible = false;
            }
        }
    }
}
