namespace Mnemonika.AppModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Mnemonic")]
    public partial class Mnemonic
    {
        [Key]
        public int IdMnemonic { get; set; }

        public int AuxId { get; set; }

        [Required]
        [StringLength(250)]
        public string MnemonicDevice { get; set; }

        public virtual Auxs Auxs { get; set; }
    }
}
