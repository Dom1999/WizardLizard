namespace LizardWizard.Shared.Models;

public class FoodItem : BaseEntity
{
    public required string Name { get; init; }

    public required EFoodUnit Unit { get; init; }

    public bool IsBuiltIn { get; init; }

    public bool IsArchived { get; set; }
}
