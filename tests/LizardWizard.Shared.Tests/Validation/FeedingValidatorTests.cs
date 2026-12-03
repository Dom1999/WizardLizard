using System.Globalization;
using LizardWizard.Shared.Models;
using LizardWizard.Shared.Validation;

namespace LizardWizard.Shared.Tests.Validation;

public class FeedingValidatorTests
{
    private static readonly DateOnly Today = new(2026, 12, 3);

    private static DateOnly D(string value) => DateOnly.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static FeedingEntry Entry(EFeedingOutcome outcome = EFeedingOutcome.Fed) => new()
    {
        ReptileId = Guid.NewGuid(),
        Date = Today,
        FeedingOutcome = outcome,
    };

    private static FoodLine Food(FeedingEntry entry, int? quantity = null) => new()
    {
        FeedingEntryId = entry.Id,
        FoodItemId = Guid.NewGuid(),
        Quantity = quantity,
    };

    private static SupplementLine Supplement(FeedingEntry entry, int? amount = null, Guid? foodLineId = null) => new()
    {
        FeedingEntryId = entry.Id,
        SupplementId = Guid.NewGuid(),
        Amount = amount,
        FoodLineId = foodLineId,
    };

    private static FeedingRecord Record(FeedingEntry entry, FoodLine[]? foods = null, SupplementLine[]? supplements = null) => new()
    {
        FeedingEntry = entry,
        FoodLines = foods ?? [],
        SupplementLines = supplements ?? [],
    };

    private static ValidationResult Validate(FeedingRecord record) => FeedingValidator.Validate(record, Today);

    // Fails with exactly one error, on the given property. The message part tells rules on the same property apart.
    private static void AssertSingleError(FeedingRecord record, string property, string messagePart)
    {
        var error = Assert.Single(Validate(record).Errors);
        Assert.Equal(property, error.Property);
        Assert.Contains(messagePart, error.Message);
    }

    // --- Valid records -----------------------------------------------------------

    [Fact]
    public void Fed_WithFoodOnly_IsValid()
    {
        var entry = Entry();

        Assert.True(Validate(Record(entry, foods: [Food(entry)])).IsValid);
    }

    [Fact]
    public void Fed_WithSupplementOnly_IsValid()
    {
        var entry = Entry();

        Assert.True(Validate(Record(entry, supplements: [Supplement(entry)])).IsValid);
    }

    [Fact]
    public void Fed_WithAttachedAndLooseSupplements_IsValid()
    {
        var entry = Entry();
        var food = Food(entry, quantity: 5);

        var record = Record(entry, [food], [Supplement(entry, 1, food.Id), Supplement(entry)]);

        Assert.True(Validate(record).IsValid);
    }

    [Fact]
    public void Refused_WithoutLines_IsValid()
    {
        Assert.True(Validate(Record(Entry(EFeedingOutcome.Refused))).IsValid);
    }

    [Fact]
    public void SameFoodOnSeveralLines_IsValid()
    {
        var entry = Entry();
        var first = Food(entry, quantity: 2);
        var second = new FoodLine { FeedingEntryId = entry.Id, FoodItemId = first.FoodItemId, Quantity = 3 };

        Assert.True(Validate(Record(entry, [first, second])).IsValid);
    }

    [Fact]
    public void SameSupplementOnTwoFoods_IsValid()
    {
        var entry = Entry();
        var first = Food(entry);
        var second = Food(entry);
        var supplement = Supplement(entry, foodLineId: first.Id);
        var sameSupplement = new SupplementLine
        {
            FeedingEntryId = entry.Id,
            SupplementId = supplement.SupplementId,
            FoodLineId = second.Id,
        };

        Assert.True(Validate(Record(entry, [first, second], [supplement, sameSupplement])).IsValid);
    }

    // --- Entry -------------------------------------------------------------------

    [Fact]
    public void ReptileId_Empty_Fails()
    {
        var entry = new FeedingEntry { ReptileId = Guid.Empty, Date = Today, FeedingOutcome = EFeedingOutcome.Fed };

        AssertSingleError(Record(entry, [Food(entry)]), nameof(FeedingEntry.ReptileId), "required");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Outcome_Unknown_FailsOnce(bool withLine)
    {
        // Neither outcome rule applies, so there is no second error with or without lines.
        var entry = Entry((EFeedingOutcome)99);
        FoodLine[] foods = withLine ? [Food(entry)] : [];

        AssertSingleError(Record(entry, foods), nameof(FeedingEntry.FeedingOutcome), "known value");
    }

    [Theory]
    [InlineData("2020-01-01")]
    [InlineData("2026-12-03")]
    public void Date_TodayOrEarlier_IsValid(string date)
    {
        var entry = Entry();
        entry.Date = D(date);

        Assert.True(Validate(Record(entry, [Food(entry)])).IsValid);
    }

    [Fact]
    public void Date_Tomorrow_Fails()
    {
        var entry = Entry();
        entry.Date = D("2026-12-04");

        AssertSingleError(Record(entry, [Food(entry)]), nameof(FeedingEntry.Date), "future");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2000)]
    public void Note_UpToMaxLength_IsValid(int length)
    {
        var entry = Entry();
        entry.Note = new string('a', length);

        Assert.True(Validate(Record(entry, [Food(entry)])).IsValid);
    }

    [Fact]
    public void Note_TooLong_Fails()
    {
        var entry = Entry();
        entry.Note = new string('a', 2001);

        AssertSingleError(Record(entry, [Food(entry)]), nameof(FeedingEntry.Note), "2000");
    }

    // --- Outcome and lines -------------------------------------------------------

    [Fact]
    public void Fed_WithoutLines_Fails()
    {
        AssertSingleError(Record(Entry()), nameof(FeedingRecord.FoodLines), "at least one");
    }

    [Fact]
    public void Refused_WithFood_Fails()
    {
        var entry = Entry(EFeedingOutcome.Refused);

        AssertSingleError(Record(entry, foods: [Food(entry)]), nameof(FeedingRecord.FoodLines), "refused");
    }

    [Fact]
    public void Refused_WithSupplement_Fails()
    {
        var entry = Entry(EFeedingOutcome.Refused);

        AssertSingleError(Record(entry, supplements: [Supplement(entry)]), nameof(FeedingRecord.FoodLines), "refused");
    }

    // --- Deleted lines -----------------------------------------------------------

    [Fact]
    public void Fed_WithOnlyDeletedLines_Fails()
    {
        var entry = Entry();
        var food = Food(entry);
        var supplement = Supplement(entry);
        food.IsDeleted = true;
        supplement.IsDeleted = true;

        AssertSingleError(Record(entry, [food], [supplement]), nameof(FeedingRecord.FoodLines), "at least one");
    }

    [Fact]
    public void Refused_WithOnlyDeletedLines_IsValid()
    {
        var entry = Entry(EFeedingOutcome.Refused);
        var food = Food(entry);
        var supplement = Supplement(entry);
        food.IsDeleted = true;
        supplement.IsDeleted = true;

        Assert.True(Validate(Record(entry, [food], [supplement])).IsValid);
    }

    [Fact]
    public void DeletedLines_AreNotChecked()
    {
        var entry = Entry();
        var badFood = new FoodLine { FeedingEntryId = Guid.NewGuid(), FoodItemId = Guid.Empty, Quantity = 0, IsDeleted = true };
        var badSupplement = new SupplementLine
        {
            FeedingEntryId = Guid.NewGuid(),
            SupplementId = Guid.Empty,
            Amount = 0,
            FoodLineId = Guid.NewGuid(),
            IsDeleted = true,
        };

        Assert.True(Validate(Record(entry, [Food(entry), badFood], [badSupplement])).IsValid);
    }

    [Fact]
    public void LineNumbers_SkipDeletedLines()
    {
        var entry = Entry();
        var deleted = Food(entry);
        deleted.IsDeleted = true;

        var record = Record(entry, [deleted, Food(entry), Food(entry, quantity: 0)]);

        AssertSingleError(record, nameof(FeedingRecord.FoodLines), "Food line 2:");
    }

    // --- Food lines --------------------------------------------------------------

    [Fact]
    public void FoodLine_OfAnotherFeeding_Fails()
    {
        var entry = Entry();

        AssertSingleError(Record(entry, [Food(Entry())]), nameof(FeedingRecord.FoodLines), "different feeding");
    }

    [Fact]
    public void FoodLine_WithoutFood_Fails()
    {
        var entry = Entry();
        var line = new FoodLine { FeedingEntryId = entry.Id, FoodItemId = Guid.Empty };

        AssertSingleError(Record(entry, [line]), nameof(FeedingRecord.FoodLines), "food is required");
    }

    [Theory]
    [InlineData(null)]
    [InlineData(1)]
    [InlineData(250)]
    public void Quantity_EmptyOrPositive_IsValid(int? quantity)
    {
        var entry = Entry();

        Assert.True(Validate(Record(entry, [Food(entry, quantity)])).IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Quantity_NotPositive_Fails(int quantity)
    {
        var entry = Entry();

        AssertSingleError(Record(entry, [Food(entry, quantity)]), nameof(FeedingRecord.FoodLines), "quantity");
    }

    // --- Supplement lines --------------------------------------------------------

    [Fact]
    public void SupplementLine_OfAnotherFeeding_Fails()
    {
        var entry = Entry();

        AssertSingleError(Record(entry, supplements: [Supplement(Entry())]), nameof(FeedingRecord.SupplementLines), "different feeding");
    }

    [Fact]
    public void SupplementLine_WithoutSupplement_Fails()
    {
        var entry = Entry();
        var line = new SupplementLine { FeedingEntryId = entry.Id, SupplementId = Guid.Empty };

        AssertSingleError(Record(entry, supplements: [line]), nameof(FeedingRecord.SupplementLines), "supplement is required");
    }

    [Theory]
    [InlineData(null)]
    [InlineData(1)]
    [InlineData(250)]
    public void Amount_EmptyOrPositive_IsValid(int? amount)
    {
        var entry = Entry();

        Assert.True(Validate(Record(entry, supplements: [Supplement(entry, amount)])).IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Amount_NotPositive_Fails(int amount)
    {
        var entry = Entry();

        AssertSingleError(Record(entry, supplements: [Supplement(entry, amount)]), nameof(FeedingRecord.SupplementLines), "amount");
    }

    [Fact]
    public void Supplement_OnUnknownFoodLine_Fails()
    {
        var entry = Entry();
        var record = Record(entry, [Food(entry)], [Supplement(entry, foodLineId: Guid.NewGuid())]);

        AssertSingleError(record, nameof(FeedingRecord.SupplementLines), "not in this feeding");
    }

    [Fact]
    public void Supplement_OnDeletedFoodLine_Fails()
    {
        var entry = Entry();
        var deleted = Food(entry);
        deleted.IsDeleted = true;
        var record = Record(entry, [deleted], [Supplement(entry, foodLineId: deleted.Id)]);

        AssertSingleError(record, nameof(FeedingRecord.SupplementLines), "not in this feeding");
    }

    [Fact]
    public void Supplement_PointingAtFoodItemInsteadOfLine_Fails()
    {
        // FoodLineId is the line's Id, not the food's.
        var entry = Entry();
        var food = Food(entry);
        var record = Record(entry, [food], [Supplement(entry, foodLineId: food.FoodItemId)]);

        AssertSingleError(record, nameof(FeedingRecord.SupplementLines), "not in this feeding");
    }

    // --- Duplicate line ids ------------------------------------------------------

    [Fact]
    public void FoodLines_SameId_Fails()
    {
        var entry = Entry();
        var line = Food(entry);

        AssertSingleError(Record(entry, [line, line]), nameof(FeedingRecord.FoodLines), "same id");
    }

    [Fact]
    public void SupplementLines_SameId_Fails()
    {
        var entry = Entry();
        var line = Supplement(entry);

        AssertSingleError(Record(entry, supplements: [line, line]), nameof(FeedingRecord.SupplementLines), "same id");
    }

    // --- Several errors at once --------------------------------------------------

    [Fact]
    public void SeveralProblems_AllReported()
    {
        var entry = Entry();
        entry.Date = D("2026-12-04");
        var record = Record(entry, [Food(entry, 0), Food(entry, -1)], [Supplement(entry, 0)]);

        var errors = Validate(record).Errors;

        Assert.Equal(4, errors.Count);
        Assert.Contains(errors, e => e.Property == nameof(FeedingEntry.Date));
        Assert.Contains(errors, e => e.Message.StartsWith("Food line 1:"));
        Assert.Contains(errors, e => e.Message.StartsWith("Food line 2:"));
        Assert.Contains(errors, e => e.Message.StartsWith("Supplement line 1:"));
    }
}
