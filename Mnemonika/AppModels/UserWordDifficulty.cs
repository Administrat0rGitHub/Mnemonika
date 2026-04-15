namespace Mnemonika.AppModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UserWordDifficulty")]
    public partial class UserWordDifficulty
    {
        [Key]
        public int IdUserWordDifficulty { get; set; }

        public int UserId { get; set; }

        public int WordId { get; set; }

        public int DifficultyId { get; set; }

        public virtual UserDifficulty UserDifficulty { get; set; }

        public virtual Users Users { get; set; }

        public virtual Words Words { get; set; }
    }
}
