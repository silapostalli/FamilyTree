namespace FamilyTree.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.FamilyMember",
                c => new
                    {
                        MemberID = c.Int(nullable: false, identity: true),
                        FirstName = c.String(nullable: false, maxLength: 50),
                        LastName = c.String(nullable: false, maxLength: 50),
                        DateOfBirth = c.DateTime(),
                        Gender = c.String(maxLength: 10),
                        OwnerUserID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.MemberID)
                .ForeignKey("dbo.User", t => t.OwnerUserID, cascadeDelete: true)
                .Index(t => t.OwnerUserID);
            
            CreateTable(
                "dbo.User",
                c => new
                    {
                        UserID = c.Int(nullable: false, identity: true),
                        Username = c.String(nullable: false, maxLength: 50),
                        PasswordHash = c.String(nullable: false, maxLength: 255),
                        Email = c.String(nullable: false, maxLength: 100),
                        FirstName = c.String(nullable: false, maxLength: 50),
                        LastName = c.String(nullable: false, maxLength: 50),
                        IDNumber = c.String(nullable: false, maxLength: 20),
                        DateOfBirth = c.DateTime(),
                        Gender = c.String(maxLength: 10),
                        CreatedDate = c.DateTime(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.UserID)
                .Index(t => t.Username, unique: true)
                .Index(t => t.Email, unique: true)
                .Index(t => t.IDNumber, unique: true);
            
            CreateTable(
                "dbo.Relationship",
                c => new
                    {
                        RelationshipID = c.Int(nullable: false, identity: true),
                        UserID = c.Int(nullable: false),
                        RelatedPersonID = c.Int(nullable: false),
                        RelationType = c.String(nullable: false, maxLength: 50),
                        StartDate = c.DateTime(),
                        CreatedDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.RelationshipID)
                .ForeignKey("dbo.User", t => t.RelatedPersonID)
                .ForeignKey("dbo.User", t => t.UserID)
                .Index(t => t.UserID)
                .Index(t => t.RelatedPersonID);
            
            CreateTable(
                "dbo.PasswordResetToken",
                c => new
                    {
                        TokenID = c.Int(nullable: false, identity: true),
                        UserID = c.Int(nullable: false),
                        ResetToken = c.String(nullable: false, maxLength: 255),
                        ExpiryDate = c.DateTime(nullable: false),
                        IsUsed = c.Boolean(nullable: false),
                        CreatedDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.TokenID)
                .ForeignKey("dbo.User", t => t.UserID, cascadeDelete: true)
                .Index(t => t.UserID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.PasswordResetToken", "UserID", "dbo.User");
            DropForeignKey("dbo.FamilyMember", "OwnerUserID", "dbo.User");
            DropForeignKey("dbo.Relationship", "UserID", "dbo.User");
            DropForeignKey("dbo.Relationship", "RelatedPersonID", "dbo.User");
            DropIndex("dbo.PasswordResetToken", new[] { "UserID" });
            DropIndex("dbo.Relationship", new[] { "RelatedPersonID" });
            DropIndex("dbo.Relationship", new[] { "UserID" });
            DropIndex("dbo.User", new[] { "IDNumber" });
            DropIndex("dbo.User", new[] { "Email" });
            DropIndex("dbo.User", new[] { "Username" });
            DropIndex("dbo.FamilyMember", new[] { "OwnerUserID" });
            DropTable("dbo.PasswordResetToken");
            DropTable("dbo.Relationship");
            DropTable("dbo.User");
            DropTable("dbo.FamilyMember");
        }
    }
}
