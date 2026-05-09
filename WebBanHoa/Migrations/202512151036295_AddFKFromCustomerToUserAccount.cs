namespace WebBanHoa.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddFKFromCustomerToUserAccount : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Customers", "UserAccountId", c => c.Long());
            CreateIndex("dbo.Customers", "UserAccountId");
            AddForeignKey("dbo.Customers", "UserAccountId", "dbo.UserAccounts", "UserId");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Customers", "UserAccountId", "dbo.UserAccounts");
            DropIndex("dbo.Customers", new[] { "UserAccountId" });
            DropColumn("dbo.Customers", "UserAccountId");
        }
    }
}
