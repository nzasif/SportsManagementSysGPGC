namespace SportsManagementSysGPGC.Database
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class SquadMember
    {
        public int SquadMemberId { get; set; }

        public int SquadId { get; set; }

        public int PlayerId { get; set; }

        public virtual Player Player { get; set; }

        public virtual Squad Squad { get; set; }
    }
}
