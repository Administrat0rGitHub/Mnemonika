namespace Mnemonika.AppModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Auxs
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Auxs()
        {
            Mnemonic = new HashSet<Mnemonic>();
            Words = new HashSet<Words>();
        }

        [Key]
        public int IdAux { get; set; }

        [Required]
        [StringLength(150)]
        public string RusWord { get; set; }

        [Required]
        [StringLength(150)]
        public string EngWord { get; set; }

        [StringLength(150)]
        public string TipicalMistake { get; set; }

        [StringLength(150)]
        public string BritishTrans { get; set; }

        [StringLength(150)]
        public string NorthAmericanTrans { get; set; }

        [StringLength(150)]
        public string Photo { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Mnemonic> Mnemonic { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Words> Words { get; set; }
    }
}
