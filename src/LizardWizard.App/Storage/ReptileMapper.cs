using LizardWizard.Shared.Models;
using System.Globalization;

namespace LizardWizard.App.Storage
{
    public static class ReptileMapper
    {
        private const string DATE_FORMAT = "yyyy-MM-dd";

        public static ReptileRow ToRow(ReptileProfile Reptile)
        {
            return new ReptileRow
            {
                Id = Reptile.Id,
                Name = Reptile.Name,
                Species = Reptile.Species,
                Status = Reptile.Status,
                StatusChangedOn = ToText(Reptile.StatusChangedOn),
                Sex = Reptile.Sex,
                BirthDate = ToText(Reptile.BirthDate),
                BirthDatePrecision = Reptile.BirthDatePrecision,
                LifeStage = Reptile.LifeStage,
                LifeStageSetOn = ToText(Reptile.LifeStageSetOn),
                ImageFileName = Reptile.ImageFileName,
                Morph = Reptile.Morph,
                AcquiredDate = ToText(Reptile.AcquiredDate),
                IsFavourite = Reptile.IsFavourite,
                CreatedAtUtc = Reptile.CreatedAtUtc,
                UpdatedAtUtc = Reptile.UpdatedAtUtc,
                IsDeleted = Reptile.IsDeleted
            };
        }

        public static ReptileProfile ToProfile(ReptileRow Row)
        {
            return new ReptileProfile
            {
                Id = Row.Id,
                Name = Row.Name,
                Species = Row.Species,
                Status = Row.Status,
                StatusChangedOn = ToDate(Row.StatusChangedOn),
                Sex = Row.Sex,
                BirthDate = ToDate(Row.BirthDate),
                BirthDatePrecision = Row.BirthDatePrecision,
                LifeStage = Row.LifeStage,
                LifeStageSetOn = ToDate(Row.LifeStageSetOn),
                ImageFileName = Row.ImageFileName,
                Morph = Row.Morph,
                AcquiredDate = ToDate(Row.AcquiredDate),
                IsFavourite = Row.IsFavourite,
                CreatedAtUtc = ToUtc(Row.CreatedAtUtc),
                UpdatedAtUtc = ToUtc(Row.UpdatedAtUtc),
                IsDeleted = Row.IsDeleted
            };
        }

        private static string? ToText(DateOnly? Date)
        {
            return Date?.ToString(DATE_FORMAT, CultureInfo.InvariantCulture);
        }

        private static DateOnly? ToDate(string? Text)
        {
            return Text is null ? null : DateOnly.ParseExact(Text, DATE_FORMAT, CultureInfo.InvariantCulture);
        }

        // SQLite returns timestamps without their UTC marking
        private static DateTime ToUtc(DateTime Value)
        {
            return DateTime.SpecifyKind(Value, DateTimeKind.Utc);
        }
    }
}
