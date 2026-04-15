namespace Mnemonika.AppModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UserWordLastReviewedDate")]
    public partial class UserWordLastReviewedDate
    {
        [Key]
        public int IdUserWordLastReviewedDate { get; set; }

        public int UserId { get; set; }

        public int WordId { get; set; }

        [Column(TypeName = "date")]
        public DateTime LastReviewedDate { get; set; }

        public virtual Users Users { get; set; }

        public virtual Words Words { get; set; }
    }
}
