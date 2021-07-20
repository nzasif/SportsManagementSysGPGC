namespace SportsManagementSysGPGC.Database
{
    using System;
    using System.Data.Entity;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;

    public partial class SportsDb : DbContext
    {
        public SportsDb()
            : base("name=SportsDb")
        {
            Database.SetInitializer<SportsDb>(null);
        }

        public virtual DbSet<C__MigrationHistory> C__MigrationHistory { get; set; }
        public virtual DbSet<AspNetRole> AspNetRoles { get; set; }
        public virtual DbSet<AspNetUserClaim> AspNetUserClaims { get; set; }
        public virtual DbSet<AspNetUserLogin> AspNetUserLogins { get; set; }
        public virtual DbSet<AspNetUser> AspNetUsers { get; set; }
        public virtual DbSet<AssetAssignment> AssetAssignments { get; set; }
        public virtual DbSet<Event> Events { get; set; }
        public virtual DbSet<Match> Matches { get; set; }
        public virtual DbSet<Player> Players { get; set; }
        public virtual DbSet<SportAsset> SportAssets { get; set; }
        public virtual DbSet<Squad> Squads { get; set; }
        public virtual DbSet<SquadMember> SquadMembers { get; set; }
        public virtual DbSet<sysdiagram> sysdiagrams { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AspNetRole>()
                .HasMany(e => e.AspNetUsers)
                .WithMany(e => e.AspNetRoles)
                .Map(m => m.ToTable("AspNetUserRoles").MapLeftKey("RoleId").MapRightKey("UserId"));

            modelBuilder.Entity<AspNetUser>()
                .HasMany(e => e.AspNetUserClaims)
                .WithRequired(e => e.AspNetUser)
                .HasForeignKey(e => e.UserId);

            modelBuilder.Entity<AspNetUser>()
                .HasMany(e => e.AspNetUserLogins)
                .WithRequired(e => e.AspNetUser)
                .HasForeignKey(e => e.UserId);

            modelBuilder.Entity<AssetAssignment>()
                .Property(e => e.ReturnStatus)
                .IsUnicode(false);

            modelBuilder.Entity<Event>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<Event>()
                .Property(e => e.Type)
                .IsUnicode(false);

            modelBuilder.Entity<Event>()
                .Property(e => e.Venue)
                .IsUnicode(false);

            modelBuilder.Entity<Event>()
                .Property(e => e.Results)
                .IsUnicode(false);

            modelBuilder.Entity<Match>()
                .Property(e => e.Type)
                .IsUnicode(false);

            modelBuilder.Entity<Match>()
                .Property(e => e.Time)
                .IsUnicode(false);

            modelBuilder.Entity<Match>()
                .Property(e => e.Results)
                .IsUnicode(false);

            modelBuilder.Entity<Match>()
                .Property(e => e.Venue)
                .IsUnicode(false);

            modelBuilder.Entity<Match>()
                .Property(e => e.Status)
                .IsUnicode(false);

            modelBuilder.Entity<Match>()
                .Property(e => e.Opponent)
                .IsUnicode(false);

            modelBuilder.Entity<Match>()
                .HasMany(e => e.AssetAssignments)
                .WithRequired(e => e.Match)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Player>()
                .Property(e => e.FullName)
                .IsUnicode(false);

            modelBuilder.Entity<Player>()
                .Property(e => e.FatherName)
                .IsUnicode(false);

            modelBuilder.Entity<Player>()
                .Property(e => e.Contact)
                .IsUnicode(false);

            modelBuilder.Entity<Player>()
                .Property(e => e.Class)
                .IsUnicode(false);

            modelBuilder.Entity<Player>()
                .Property(e => e.Position)
                .IsUnicode(false);

            modelBuilder.Entity<Player>()
                .Property(e => e.TeamName)
                .IsUnicode(false);

            modelBuilder.Entity<Player>()
                .Property(e => e.ImgUrl)
                .IsUnicode(false);

            modelBuilder.Entity<Player>()
                .HasMany(e => e.AssetAssignments)
                .WithRequired(e => e.Player)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Player>()
                .HasMany(e => e.SquadMembers)
                .WithRequired(e => e.Player)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SportAsset>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<SportAsset>()
                .Property(e => e.Brand)
                .IsUnicode(false);

            modelBuilder.Entity<SportAsset>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<SportAsset>()
                .Property(e => e.Status)
                .IsUnicode(false);

            modelBuilder.Entity<SportAsset>()
                .Property(e => e.Category)
                .IsUnicode(false);

            modelBuilder.Entity<SportAsset>()
                .HasMany(e => e.AssetAssignments)
                .WithRequired(e => e.SportAsset)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Squad>()
                .Property(e => e.Name)
                .IsUnicode(false);
        }
    }
}
