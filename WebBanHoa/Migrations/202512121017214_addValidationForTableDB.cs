namespace WebBanHoa.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addValidationForTableDB : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Customers", "FullName", c => c.String(nullable: false, maxLength: 1000));
            AlterColumn("dbo.Customers", "Phone", c => c.String(nullable: false));
            AlterColumn("dbo.Flower_Supplier", "Name", c => c.String(nullable: false, maxLength: 1000));
            AlterColumn("dbo.Flower_Supplier", "Phone", c => c.String(nullable: false));
            AlterColumn("dbo.Orders", "CustomerName", c => c.String(nullable: false, maxLength: 1000));
            AlterColumn("dbo.Orders", "Phone", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Orders", "Phone", c => c.String());
            AlterColumn("dbo.Orders", "CustomerName", c => c.String());
            AlterColumn("dbo.Flower_Supplier", "Phone", c => c.String());
            AlterColumn("dbo.Flower_Supplier", "Name", c => c.String());
            AlterColumn("dbo.Customers", "Phone", c => c.String());
            AlterColumn("dbo.Customers", "FullName", c => c.String());
        }
    }
}
