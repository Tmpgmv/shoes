namespace shoes.AppModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Work")]
    public partial class Work
    {
        [Key]
        public int IdWork { get; set; }

        [Column(TypeName = "date")]
        public DateTime Date { get; set; }

        public int EmployeeId { get; set; }

        [Column(TypeName = "ntext")]
        [Required]
        public string WorkDescription { get; set; }

        public int ConditionId { get; set; }

        public virtual Condition Condition { get; set; }

        public virtual Employee Employee { get; set; }
    }
}
