namespace SportsManagementSysGPGC.Database
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Match
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Match()
        {
            AssetAssignments = new HashSet<AssetAssignment>();
        }

        public int MatchId { get; set; }

        [Required]
        [StringLength(30)]
        public string Type { get; set; }

        [Column(TypeName = "date")]
        public DateTime Date { get; set; }

        [Required]
        [StringLength(30)]
        public string Time { get; set; }

        [StringLength(150)]
        public string Results { get; set; }

        [Required]
        [StringLength(120)]
        public string Venue { get; set; }

        [StringLength(20)]
        public string Status { get; set; }

        [StringLength(90)]
        public string Opponent { get; set; }

        public int EventId { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AssetAssignment> AssetAssignments { get; set; }

        public virtual Event Event { get; set; }
    }
}
