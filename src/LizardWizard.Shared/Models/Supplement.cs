namespace LizardWizard.Shared.Models;

public class Supplement : BaseEntity
{
    public required string Name { get; init; }

    public bool HasCalcium { get; init; }

    public bool HasD3 { get; init; }

    public bool HasMultivitamin { get; init; }

    public bool IsBuiltIn { get; init; }

    public bool IsArchived { get; set; }
}
