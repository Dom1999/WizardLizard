using LizardWizard.Shared.Models;
using LizardWizard.Shared.Validation;

namespace LizardWizard.Shared.Tests.Validation;

public class ReptileNoteValidatorTests
{
    private static ReptileNote Valid() => new()
    {
        ReptileId = Guid.NewGuid(),
        Body = "Shed completely overnight.",
    };

    private static void AssertSingleError(ReptileNote note, string property)
    {
        var error = Assert.Single(ReptileNoteValidator.Validate(note).Errors);
        Assert.Equal(property, error.Property);
    }

    [Fact]
    public void RequiredFieldsOnly_IsValid()
    {
        Assert.True(ReptileNoteValidator.Validate(Valid()).IsValid);
    }

    [Fact]
    public void ReptileId_Empty_Fails()
    {
        var note = new ReptileNote { ReptileId = Guid.Empty, Body = "Text" };

        AssertSingleError(note, nameof(ReptileNote.ReptileId));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(50)]
    public void Title_UpToMaxLength_IsValid(int length)
    {
        var note = Valid();
        note.Title = new string('a', length);

        Assert.True(ReptileNoteValidator.Validate(note).IsValid);
    }

    [Fact]
    public void Title_TooLong_Fails()
    {
        var note = Valid();
        note.Title = new string('a', 51);

        AssertSingleError(note, nameof(ReptileNote.Title));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\n")]
    [InlineData(null)]
    public void Body_Empty_Fails(string? body)
    {
        var note = Valid();
        note.Body = body!;

        AssertSingleError(note, nameof(ReptileNote.Body));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2000)]
    public void Body_UpToMaxLength_IsValid(int length)
    {
        var note = Valid();
        note.Body = new string('a', length);

        Assert.True(ReptileNoteValidator.Validate(note).IsValid);
    }

    [Fact]
    public void Body_TooLong_Fails()
    {
        var note = Valid();
        note.Body = new string('a', 2001);

        AssertSingleError(note, nameof(ReptileNote.Body));
    }

    [Fact]
    public void SeveralProblems_AllReported()
    {
        var note = new ReptileNote { ReptileId = Guid.Empty, Title = new string('a', 51), Body = "" };

        Assert.Equal(3, ReptileNoteValidator.Validate(note).Errors.Count);
    }
}
