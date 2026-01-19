namespace MuzikalenMagazinProekt.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Initial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Instruments",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Quantity = c.Int(nullable: false),
                        InstrumentTypeId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.InstrumentTypes", t => t.InstrumentTypeId, cascadeDelete: true)
                .Index(t => t.InstrumentTypeId);
            
            CreateTable(
                "dbo.InstrumentTypes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NameType = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Username = c.String(),
                        Password = c.String(),
                        Role = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Instruments", "InstrumentTypeId", "dbo.InstrumentTypes");
            DropIndex("dbo.Instruments", new[] { "InstrumentTypeId" });
            DropTable("dbo.Users");
            DropTable("dbo.InstrumentTypes");
            DropTable("dbo.Instruments");
        }
    }
}
