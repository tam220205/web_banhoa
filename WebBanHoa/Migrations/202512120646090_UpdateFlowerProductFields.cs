namespace WebBanHoa.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateFlowerProductFields : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Flower_Product", "Name", c => c.String(nullable: false, maxLength: 1000));
            AlterColumn("dbo.Flower_Product", "ImageUrl", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Flower_Product", "ImageUrl", c => c.String());
            AlterColumn("dbo.Flower_Product", "Name", c => c.String());
        }
    }
}
