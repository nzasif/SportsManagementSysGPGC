namespace SportsManagementSysGPGC.Database
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Player
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Player()
        {
            AssetAssignments = new HashSet<AssetAssignment>();
            SquadMembers = new HashSet<SquadMember>();
        }

        public int PlayerId { get; set; }

        [Required]
        [StringLength(50)]
        public string FullName { get; set; }

        [Required]
        [StringLength(50)]
        public string FatherName { get; set; }

        [StringLength(16)]
        public string Contact { get; set; }

        [Required]
        [StringLength(20)]
        public string Class { get; set; }

        [Column(TypeName = "date")]
        public DateTime JoiningDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime LeavingDate { get; set; }

        [Required]
        [StringLength(50)]
        public string Position { get; set; }

        [Column(TypeName = "date")]
        public DateTime DOB { get; set; }

        [Required]
        [StringLength(70)]
        public string TeamName { get; set; }

        public bool IsRemoved { get; set; }

        [Column(TypeName = "text")]
        public string ImgUrl { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AssetAssignment> AssetAssignments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SquadMember> SquadMembers { get; set; }
    }
}
