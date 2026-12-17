namespace LizardWizard.Shared.Models
{
    public class FeedingEntry : BaseEntity
    {
        required public Guid ReptileId { get; init; }
        
        required public DateOnly Date {  get; set; }

        required public EFeedingOutcome FeedingOutcome { get; set; }

        public string? Note { get; set; }
    }
}
