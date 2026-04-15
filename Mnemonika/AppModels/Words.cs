namespace Mnemonika.AppModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Words
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Words()
        {
            UserWordDifficulty = new HashSet<UserWordDifficulty>();
            UserWordLastReviewedDate = new HashSet<UserWordLastReviewedDate>();
        }

        [Key]
        public int IdWord { get; set; }

        public int PartOfSpeechId { get; set; }

        public int ThemeId { get; set; }

        public int AuxId { get; set; }

        public int? DifficultyId { get; set; }

        public int UserId { get; set; }

        [StringLength(500)]
        public string Example { get; set; }

        [StringLength(150)]
        public string Hint { get; set; }

        public bool BasicExampleMark { get; set; }

        public bool GeneralCardMark { get; set; }

        public virtual Auxs Auxs { get; set; }

        public virtual Difficulty Difficulty { get; set; }

        public virtual PartOfSpeech PartOfSpeech { get; set; }

        public virtual Theme Theme { get; set; }

        public virtual Users Users { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserWordDifficulty> UserWordDifficulty { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserWordLastReviewedDate> UserWordLastReviewedDate { get; set; }
    }
}
