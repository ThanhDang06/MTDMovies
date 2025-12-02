namespace MTDMovies.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateModels : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Users", "User_IDUser", "dbo.Users");
            DropForeignKey("dbo.Users", "Role_IDRole", "dbo.Roles");
            DropIndex("dbo.Users", new[] { "User_IDUser" });
            DropIndex("dbo.Users", new[] { "Role_IDRole" });
            RenameColumn(table: "dbo.Users", name: "Role_IDRole", newName: "IDRole");
            AddColumn("dbo.Users", "Username", c => c.String());
            AddColumn("dbo.Users", "Password", c => c.String());
            AddColumn("dbo.Users", "Email", c => c.String());
            AddColumn("dbo.Users", "FullName", c => c.String());
            AddColumn("dbo.Payments", "IDSub", c => c.Int(nullable: false));
            AddColumn("dbo.UserSubscriptions", "EndDate", c => c.DateTime(nullable: false));
            AlterColumn("dbo.Users", "IDRole", c => c.Int(nullable: false));
            CreateIndex("dbo.Users", "IDRole");
            CreateIndex("dbo.Payments", "IDSub");
            AddForeignKey("dbo.Payments", "IDSub", "dbo.Subscriptions", "IDSub", cascadeDelete: true);
            AddForeignKey("dbo.Users", "IDRole", "dbo.Roles", "IDRole", cascadeDelete: true);
            DropColumn("dbo.Users", "RoleName");
            DropColumn("dbo.Users", "User_IDUser");
            DropColumn("dbo.UserSubscriptions", "ExpiredDate");
        }
        
        public override void Down()
        {
            AddColumn("dbo.UserSubscriptions", "ExpiredDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Users", "User_IDUser", c => c.Int());
            AddColumn("dbo.Users", "RoleName", c => c.String());
            DropForeignKey("dbo.Users", "IDRole", "dbo.Roles");
            DropForeignKey("dbo.Payments", "IDSub", "dbo.Subscriptions");
            DropIndex("dbo.Payments", new[] { "IDSub" });
            DropIndex("dbo.Users", new[] { "IDRole" });
            AlterColumn("dbo.Users", "IDRole", c => c.Int());
            DropColumn("dbo.UserSubscriptions", "EndDate");
            DropColumn("dbo.Payments", "IDSub");
            DropColumn("dbo.Users", "FullName");
            DropColumn("dbo.Users", "Email");
            DropColumn("dbo.Users", "Password");
            DropColumn("dbo.Users", "Username");
            RenameColumn(table: "dbo.Users", name: "IDRole", newName: "Role_IDRole");
            CreateIndex("dbo.Users", "Role_IDRole");
            CreateIndex("dbo.Users", "User_IDUser");
            AddForeignKey("dbo.Users", "Role_IDRole", "dbo.Roles", "IDRole");
            AddForeignKey("dbo.Users", "User_IDUser", "dbo.Users", "IDUser");
        }
    }
}
