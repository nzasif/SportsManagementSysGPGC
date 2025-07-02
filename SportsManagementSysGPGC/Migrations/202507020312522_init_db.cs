namespace SportsManagementSysGPGC.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class init_db : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AssetAssignments",
                c => new
                    {
                        AssignmentId = c.Int(nullable: false, identity: true),
                        AssetId = c.Int(nullable: false),
                        PlayerId = c.Int(nullable: false),
                        MatchId = c.Int(nullable: false),
                        AssignmentDate = c.DateTime(nullable: false, storeType: "date"),
                        IsReturned = c.Boolean(nullable: false),
                        ReturnDate = c.DateTime(nullable: false, storeType: "date"),
                        ReturnStatus = c.String(unicode: false, storeType: "text"),
                    })
                .PrimaryKey(t => t.AssignmentId)
                .ForeignKey("dbo.Matches", t => t.MatchId, cascadeDelete: true)
                .ForeignKey("dbo.Players", t => t.PlayerId, cascadeDelete: true)
                .ForeignKey("dbo.SportAssets", t => t.AssetId, cascadeDelete: true)
                .Index(t => t.AssetId)
                .Index(t => t.PlayerId)
                .Index(t => t.MatchId);
            
            CreateTable(
                "dbo.Matches",
                c => new
                    {
                        MatchId = c.Int(nullable: false, identity: true),
                        Type = c.String(nullable: false, maxLength: 30),
                        Date = c.DateTime(nullable: false, storeType: "date"),
                        Time = c.String(nullable: false, maxLength: 30),
                        Results = c.String(maxLength: 150),
                        Venue = c.String(nullable: false, maxLength: 120),
                        Status = c.String(maxLength: 20),
                        Opponent = c.String(maxLength: 90),
                        EventId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.MatchId)
                .ForeignKey("dbo.Events", t => t.EventId, cascadeDelete: true)
                .Index(t => t.EventId);
            
            CreateTable(
                "dbo.Events",
                c => new
                    {
                        EventId = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 150),
                        Type = c.String(nullable: false, maxLength: 50),
                        StartDate = c.DateTime(nullable: false, storeType: "date"),
                        EndDate = c.DateTime(nullable: false, storeType: "date"),
                        Venue = c.String(nullable: false, maxLength: 120),
                        Results = c.String(unicode: false, storeType: "text"),
                    })
                .PrimaryKey(t => t.EventId);
            
            CreateTable(
                "dbo.Players",
                c => new
                    {
                        PlayerId = c.Int(nullable: false, identity: true),
                        FullName = c.String(nullable: false, maxLength: 50),
                        FatherName = c.String(nullable: false, maxLength: 50),
                        Contact = c.String(maxLength: 16),
                        Class = c.String(nullable: false, maxLength: 20),
                        JoiningDate = c.DateTime(nullable: false, storeType: "date"),
                        LeavingDate = c.DateTime(nullable: false, storeType: "date"),
                        Position = c.String(nullable: false, maxLength: 50),
                        DOB = c.DateTime(nullable: false, storeType: "date"),
                        TeamName = c.String(nullable: false, maxLength: 70),
                        IsRemoved = c.Boolean(nullable: false),
                        ImgUrl = c.String(unicode: false, storeType: "text"),
                    })
                .PrimaryKey(t => t.PlayerId);
            
            CreateTable(
                "dbo.SquadMembers",
                c => new
                    {
                        SquadMemberId = c.Int(nullable: false, identity: true),
                        SquadId = c.Int(nullable: false),
                        PlayerId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.SquadMemberId)
                .ForeignKey("dbo.Players", t => t.PlayerId, cascadeDelete: true)
                .ForeignKey("dbo.Squad", t => t.SquadId, cascadeDelete: true)
                .Index(t => t.SquadId)
                .Index(t => t.PlayerId);
            
            CreateTable(
                "dbo.Squad",
                c => new
                    {
                        SquadId = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 40),
                        CreatingDate = c.DateTime(nullable: false, storeType: "date"),
                        EventId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.SquadId);
            
            CreateTable(
                "dbo.SportAssets",
                c => new
                    {
                        AssetId = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 50),
                        Brand = c.String(maxLength: 50),
                        Code = c.String(nullable: false, maxLength: 5),
                        UnitPrice = c.Int(nullable: false),
                        PurchaseDate = c.DateTime(nullable: false, storeType: "date"),
                        Status = c.String(nullable: false, maxLength: 120),
                        IsAvailable = c.Boolean(nullable: false),
                        Category = c.String(nullable: false, maxLength: 50),
                    })
                .PrimaryKey(t => t.AssetId);
            
            CreateTable(
                "dbo.AspNetRoles",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Name = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "RoleNameIndex");
            
            CreateTable(
                "dbo.AspNetUserRoles",
                c => new
                    {
                        UserId = c.String(nullable: false, maxLength: 128),
                        RoleId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.UserId, t.RoleId })
                .ForeignKey("dbo.AspNetRoles", t => t.RoleId, cascadeDelete: true)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId)
                .Index(t => t.RoleId);
            
            CreateTable(
                "dbo.sysdiagrams",
                c => new
                    {
                        diagram_id = c.Int(nullable: false, identity: true),
                        name = c.String(nullable: false, maxLength: 128),
                        principal_id = c.Int(nullable: false),
                        version = c.Int(),
                        definition = c.Binary(),
                    })
                .PrimaryKey(t => t.diagram_id);
            
            CreateTable(
                "dbo.AspNetUsers",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Email = c.String(maxLength: 256),
                        EmailConfirmed = c.Boolean(nullable: false),
                        PasswordHash = c.String(),
                        SecurityStamp = c.String(),
                        PhoneNumber = c.String(),
                        PhoneNumberConfirmed = c.Boolean(nullable: false),
                        TwoFactorEnabled = c.Boolean(nullable: false),
                        LockoutEndDateUtc = c.DateTime(),
                        LockoutEnabled = c.Boolean(nullable: false),
                        AccessFailedCount = c.Int(nullable: false),
                        UserName = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.UserName, unique: true, name: "UserNameIndex");
            
            CreateTable(
                "dbo.AspNetUserClaims",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(nullable: false, maxLength: 128),
                        ClaimType = c.String(),
                        ClaimValue = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.AspNetUserLogins",
                c => new
                    {
                        LoginProvider = c.String(nullable: false, maxLength: 128),
                        ProviderKey = c.String(nullable: false, maxLength: 128),
                        UserId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.LoginProvider, t.ProviderKey, t.UserId })
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AspNetUserRoles", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserLogins", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserClaims", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserRoles", "RoleId", "dbo.AspNetRoles");
            DropForeignKey("dbo.AssetAssignments", "AssetId", "dbo.SportAssets");
            DropForeignKey("dbo.SquadMembers", "SquadId", "dbo.Squad");
            DropForeignKey("dbo.SquadMembers", "PlayerId", "dbo.Players");
            DropForeignKey("dbo.AssetAssignments", "PlayerId", "dbo.Players");
            DropForeignKey("dbo.Matches", "EventId", "dbo.Events");
            DropForeignKey("dbo.AssetAssignments", "MatchId", "dbo.Matches");
            DropIndex("dbo.AspNetUserLogins", new[] { "UserId" });
            DropIndex("dbo.AspNetUserClaims", new[] { "UserId" });
            DropIndex("dbo.AspNetUsers", "UserNameIndex");
            DropIndex("dbo.AspNetUserRoles", new[] { "RoleId" });
            DropIndex("dbo.AspNetUserRoles", new[] { "UserId" });
            DropIndex("dbo.AspNetRoles", "RoleNameIndex");
            DropIndex("dbo.SquadMembers", new[] { "PlayerId" });
            DropIndex("dbo.SquadMembers", new[] { "SquadId" });
            DropIndex("dbo.Matches", new[] { "EventId" });
            DropIndex("dbo.AssetAssignments", new[] { "MatchId" });
            DropIndex("dbo.AssetAssignments", new[] { "PlayerId" });
            DropIndex("dbo.AssetAssignments", new[] { "AssetId" });
            DropTable("dbo.AspNetUserLogins");
            DropTable("dbo.AspNetUserClaims");
            DropTable("dbo.AspNetUsers");
            DropTable("dbo.sysdiagrams");
            DropTable("dbo.AspNetUserRoles");
            DropTable("dbo.AspNetRoles");
            DropTable("dbo.SportAssets");
            DropTable("dbo.Squad");
            DropTable("dbo.SquadMembers");
            DropTable("dbo.Players");
            DropTable("dbo.Events");
            DropTable("dbo.Matches");
            DropTable("dbo.AssetAssignments");
        }
    }
}
