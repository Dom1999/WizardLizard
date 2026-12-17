using System;
using System.Collections.Generic;
using System.Text;

namespace LizardWizard.Shared.Models
{
    public class ReptileProfile : BaseEntity
    {
        required public string Name {  get; set; }

        required public ESpecies Species { get; set; }

        public required EStatus Status { get; set; }

        public DateOnly? StatusChangedOn { get; set; }

        public ESex Sex { get; set; } = ESex.Unknown;

        public DateOnly? BirthDate { get; set; }

        public EBirthDatePrecision? BirthDatePrecision { get; set; }

        public ELifeStage? LifeStage { get; set; }

        public DateOnly? LifeStageSetOn {  get; set; }

        public string? ImageFileName { get; set; }

        public string? Morph {  get; set; }

        public DateOnly? AcquiredDate {  get; set; }

        public bool IsFavourite { get; set; }
    }
}
