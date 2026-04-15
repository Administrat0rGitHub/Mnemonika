namespace Mnemonika.AppModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UserDifficulty")]
    public partial class UserDifficulty
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public UserDifficulty()
        {
            UserWordDifficulty = new HashSet<UserWordDifficulty>();
        }

        [Key]
        public int IdDifficulty { get; set; }

        [Required]
        [StringLength(100)]
        public string Difficulty { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserWordDifficulty> UserWordDifficulty { get; set; }
    }
}
