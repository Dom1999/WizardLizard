using LizardWizard.Shared.Models;
using SQLite;

namespace LizardWizard.App.Storage
{
    [Table("Reptile")]
    public class ReptileRow
    {
        [PrimaryKey]
        public Guid Id { get; set; }
        
        [NotNull]
        public string Name { get; set; } = "";
        
        [NotNull]
        public ESpecies Species {  get; set; }
        
        [NotNull]
        public EStatus Status {  get; set; }
        
        [NotNull]
        public ESex Sex {  get; set; }
        
        [NotNull]
        public bool IsFavourite {  get; set; }
        
        [NotNull]
        public bool IsDeleted {  get; set; }

        [NotNull]
        public DateTime CreatedAtUtc { get; set; }

        [NotNull]
        public DateTime UpdatedAtUtc { get; set; }

        public string? StatusChangedOn { get; set; }
        
        public string? BirthDate {  get; set; }
        
        public string? LifeStageSetOn {  get; set; }
        
        public string? AcquiredDate {  get; set; }
        
        public EBirthDatePrecision? BirthDatePrecision {  get; set; }
        
        public ELifeStage? LifeStage { get; set; }
         
        public string? ImageFileName { get; set; }

        public string? Morph { get; set; }

        
    }
}
