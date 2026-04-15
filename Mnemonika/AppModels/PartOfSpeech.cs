namespace Mnemonika.AppModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PartOfSpeech")]
    public partial class PartOfSpeech
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public PartOfSpeech()
        {
            Words = new HashSet<Words>();
        }

        [Key]
        public int IdPartOfSpeech { get; set; }

        [Column("PartOfSpeech")]
        [Required]
        [StringLength(50)]
        public string PartOfSpeech1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Words> Words { get; set; }
    }
}
