using LizardWizard.Shared.Models;

namespace LizardWizard.Shared.Tests;

public class BuiltInCatalogTests
{
    // These values are pinned on purpose. If one of these tests fails, a built-in GUID was changed,
    // which would duplicate the item on existing installs and break sync. Revert the change instead.
    [Theory]
    [InlineData("Calcium without D3", "6ac78daf-5d40-45a0-9f6b-f16e455c9a63", true, false, false)]
    [InlineData("Calcium with D3", "58ff8271-8e00-47a9-a51f-6e082563a6fc", true, true, false)]
    [InlineData("Multivitamin", "9be8a974-9673-46fd-850a-1396742b1ebe", false, false, true)]
    [InlineData("Multivitamin with D3", "dc8dad04-cf28-4295-8d34-df6b30face0c", false, true, true)]
    public void Supplement_HasPinnedIdAndComposition(string name, string id, bool calcium, bool d3, bool multivitamin)
    {
        var supplement = Assert.Single(BuiltInCatalog.Supplements, s => s.Name == name);

        Assert.Equal(new Guid(id), supplement.Id);
        Assert.Equal(calcium, supplement.HasCalcium);
        Assert.Equal(d3, supplement.HasD3);
        Assert.Equal(multivitamin, supplement.HasMultivitamin);
    }

    [Theory]
    [InlineData("Cricket", "3d87c766-566d-4ae7-a9af-72fe1c2e835f", EFoodUnit.Count)]
    [InlineData("Dubia roach", "d7facc19-b2d2-49a1-9eb8-a5566516b2ef", EFoodUnit.Count)]
    [InlineData("Mealworm", "e75fafe4-04d9-4d66-b096-50285ae55f95", EFoodUnit.Count)]
    [InlineData("Superworm", "f54990b2-7ce1-4dbe-a1ee-52c8681bb9dd", EFoodUnit.Count)]
    [InlineData("Waxworm", "fe4b74ff-35d8-4422-af3d-647fe4c3ec17", EFoodUnit.Count)]
    [InlineData("Leafy greens", "a6e1afd7-4eef-4eae-b661-d870f9c59068", EFoodUnit.Portion)]
    [InlineData("Vegetables", "618c1e9b-0a12-4029-b5d0-f614085f4981", EFoodUnit.Portion)]
    [InlineData("Fruit", "ff096732-eed5-4d78-bf30-6545c681dbc3", EFoodUnit.Portion)]
    public void FoodItem_HasPinnedIdAndUnit(string name, string id, EFoodUnit unit)
    {
        var food = Assert.Single(BuiltInCatalog.FoodItems, f => f.Name == name);

        Assert.Equal(new Guid(id), food.Id);
        Assert.Equal(unit, food.Unit);
    }

    [Fact]
    public void Catalog_HasExpectedCounts()
    {
        Assert.Equal(4, BuiltInCatalog.Supplements.Count);
        Assert.Equal(8, BuiltInCatalog.FoodItems.Count);
    }

    [Fact]
    public void AllIds_AreUnique()
    {
        var ids = BuiltInCatalog.Supplements.Select(s => s.Id)
            .Concat(BuiltInCatalog.FoodItems.Select(f => f.Id))
            .ToList();

        Assert.Equal(ids.Count, ids.Distinct().Count());
    }

    [Fact]
    public void AllItems_AreBuiltInAndNotArchivedOrDeleted()
    {
        Assert.All(BuiltInCatalog.Supplements, s =>
        {
            Assert.True(s.IsBuiltIn);
            Assert.False(s.IsArchived);
            Assert.False(s.IsDeleted);
        });
        Assert.All(BuiltInCatalog.FoodItems, f =>
        {
            Assert.True(f.IsBuiltIn);
            Assert.False(f.IsArchived);
            Assert.False(f.IsDeleted);
        });
    }

    [Fact]
    public void AllItems_HaveFixedTimestamps()
    {
        Assert.All(BuiltInCatalog.Supplements, s => Assert.Equal(BuiltInCatalog.CreatedAtUtc, s.CreatedAtUtc));
        Assert.All(BuiltInCatalog.FoodItems, f => Assert.Equal(BuiltInCatalog.CreatedAtUtc, f.CreatedAtUtc));
    }
}
