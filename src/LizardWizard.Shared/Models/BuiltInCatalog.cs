namespace LizardWizard.Shared.Models;

/// <summary>
/// Built-in catalog rows with fixed IDs, so every device (and a future sync) agrees on them.
/// Never change these GUIDs once the app has shipped. To retire an item, archive it.
/// </summary>
public static class BuiltInCatalog
{
    public static readonly DateTime CreatedAtUtc = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    // Supplements
    public static readonly Guid CalciumWithoutD3Id = new("6ac78daf-5d40-45a0-9f6b-f16e455c9a63");
    public static readonly Guid CalciumWithD3Id = new("58ff8271-8e00-47a9-a51f-6e082563a6fc");
    public static readonly Guid MultivitaminId = new("9be8a974-9673-46fd-850a-1396742b1ebe");
    public static readonly Guid MultivitaminWithD3Id = new("dc8dad04-cf28-4295-8d34-df6b30face0c");

    // Food items
    public static readonly Guid CricketId = new("3d87c766-566d-4ae7-a9af-72fe1c2e835f");
    public static readonly Guid DubiaRoachId = new("d7facc19-b2d2-49a1-9eb8-a5566516b2ef");
    public static readonly Guid MealwormId = new("e75fafe4-04d9-4d66-b096-50285ae55f95");
    public static readonly Guid SuperwormId = new("f54990b2-7ce1-4dbe-a1ee-52c8681bb9dd");
    public static readonly Guid WaxwormId = new("fe4b74ff-35d8-4422-af3d-647fe4c3ec17");
    public static readonly Guid LeafyGreensId = new("a6e1afd7-4eef-4eae-b661-d870f9c59068");
    public static readonly Guid VegetablesId = new("618c1e9b-0a12-4029-b5d0-f614085f4981");
    public static readonly Guid FruitId = new("ff096732-eed5-4d78-bf30-6545c681dbc3");

    public static IReadOnlyList<Supplement> Supplements { get; } =
    [
        CreateSupplement(CalciumWithoutD3Id, "Calcium without D3", calcium: true, d3: false, multivitamin: false),
        CreateSupplement(CalciumWithD3Id, "Calcium with D3", calcium: true, d3: true, multivitamin: false),
        CreateSupplement(MultivitaminId, "Multivitamin", calcium: false, d3: false, multivitamin: true),
        CreateSupplement(MultivitaminWithD3Id, "Multivitamin with D3", calcium: false, d3: true, multivitamin: true),
    ];

    public static IReadOnlyList<FoodItem> FoodItems { get; } =
    [
        CreateFoodItem(CricketId, "Cricket", EFoodUnit.Count),
        CreateFoodItem(DubiaRoachId, "Dubia roach", EFoodUnit.Count),
        CreateFoodItem(MealwormId, "Mealworm", EFoodUnit.Count),
        CreateFoodItem(SuperwormId, "Superworm", EFoodUnit.Count),
        CreateFoodItem(WaxwormId, "Waxworm", EFoodUnit.Count),
        CreateFoodItem(LeafyGreensId, "Leafy greens", EFoodUnit.Portion),
        CreateFoodItem(VegetablesId, "Vegetables", EFoodUnit.Portion),
        CreateFoodItem(FruitId, "Fruit", EFoodUnit.Portion),
    ];

    private static Supplement CreateSupplement(Guid id, string name, bool calcium, bool d3, bool multivitamin) => new()
    {
        Id = id,
        CreatedAtUtc = CreatedAtUtc,
        UpdatedAtUtc = CreatedAtUtc,
        Name = name,
        HasCalcium = calcium,
        HasD3 = d3,
        HasMultivitamin = multivitamin,
        IsBuiltIn = true,
    };

    private static FoodItem CreateFoodItem(Guid id, string name, EFoodUnit unit) => new()
    {
        Id = id,
        CreatedAtUtc = CreatedAtUtc,
        UpdatedAtUtc = CreatedAtUtc,
        Name = name,
        Unit = unit,
        IsBuiltIn = true,
    };
}
