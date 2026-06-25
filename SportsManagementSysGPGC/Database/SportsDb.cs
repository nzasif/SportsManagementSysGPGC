namespace SportsManagementSysGPGC.Database
{
    using Microsoft.AspNet.Identity.EntityFramework;
    using SportsManagementSysGPGC.Models;
    using System;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity;
    using System.Linq;

    public partial class SportsDb : IdentityDbContext<ApplicationUser>
    {
        public SportsDb()
            : base("name=SportsDb")
        {
            Database.SetInitializer<SportsDb>(null);
        }
        public static SportsDb Create()
        {
            return new SportsDb();
        }
        public virtual DbSet<Event> Events { get; set; }
        public virtual DbSet<Match> Matches { get; set; }
        public virtual DbSet<Player> Players { get; set; }
        public virtual DbSet<AssetAssignment> AssetAssignments { get; set; }
        public virtual DbSet<SportAsset> SportAssets { get; set; }
        public virtual DbSet<Squad> Squads { get; set; }
        public virtual DbSet<SquadMember> SquadMembers { get; set; }
        public virtual DbSet<sysdiagram> sysdiagrams { get; set; }

        //protected override void OnModelCreating(DbModelBuilder modelBuilder)
        //{
        //    modelBuilder.Entity<AssetAssignment>()
        //        .Property(e => e.ReturnStatus)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<Event>()
        //        .Property(e => e.Name)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<Event>()
        //        .Property(e => e.Type)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<Event>()
        //        .Property(e => e.Venue)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<Event>()
        //        .Property(e => e.Results)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<Match>()
        //        .Property(e => e.Type)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<Match>()
        //        .Property(e => e.Time)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<Match>()
        //        .Property(e => e.Results)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<Match>()
        //        .Property(e => e.Venue)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<Match>()
        //        .Property(e => e.Status)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<Match>()
        //        .Property(e => e.Opponent)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<Match>()
        //        .HasMany(e => e.AssetAssignments)
        //        .WithRequired(e => e.Match)
        //        .WillCascadeOnDelete(false);

        //    modelBuilder.Entity<Player>()
        //        .Property(e => e.FullName)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<Player>()
        //        .Property(e => e.FatherName)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<Player>()
        //        .Property(e => e.Contact)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<Player>()
        //        .Property(e => e.Class)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<Player>()
        //        .Property(e => e.Position)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<Player>()
        //        .Property(e => e.TeamName)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<Player>()
        //        .Property(e => e.ImgUrl)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<Player>()
        //        .HasMany(e => e.AssetAssignments)
        //        .WithRequired(e => e.Player)
        //        .WillCascadeOnDelete(false);

        //    modelBuilder.Entity<Player>()
        //        .HasMany(e => e.SquadMembers)
        //        .WithRequired(e => e.Player)
        //        .WillCascadeOnDelete(false);

        //    modelBuilder.Entity<SportAsset>()
        //        .Property(e => e.Name)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<SportAsset>()
        //        .Property(e => e.Brand)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<SportAsset>()
        //        .Property(e => e.Code)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<SportAsset>()
        //        .Property(e => e.Status)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<SportAsset>()
        //        .Property(e => e.Category)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<SportAsset>()
        //        .HasMany(e => e.AssetAssignments)
        //        .WithRequired(e => e.SportAsset)
        //        .WillCascadeOnDelete(false);

        //    modelBuilder.Entity<Squad>()
        //        .Property(e => e.Name)
        //        .IsUnicode(false);
        //}
    }
}
