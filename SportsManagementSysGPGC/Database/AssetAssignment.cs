namespace SportsManagementSysGPGC.Database
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class AssetAssignment
    {
        [Key]
        public int AssignmentId { get; set; }

        public int AssetId { get; set; }

        public int PlayerId { get; set; }

        public int MatchId { get; set; }

        [Column(TypeName = "date")]
        public DateTime AssignmentDate { get; set; }

        public bool IsReturned { get; set; }

        [Column(TypeName = "date")]
        public DateTime ReturnDate { get; set; }

        [Column(TypeName = "text")]
        public string ReturnStatus { get; set; }

        public virtual Match Match { get; set; }

        public virtual Player Player { get; set; }

        public virtual SportAsset SportAsset { get; set; }
    }
}
