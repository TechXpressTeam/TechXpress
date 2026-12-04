using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using TechXpress.Data.Models.Contexts;

#nullable disable

namespace TechXpress.Data.Migrations
{
    [DbContext(typeof(TechXpressDbContext))]
    [Migration("20261126195000_ConvertStorePricesToEgp")]
    public partial class ConvertStorePricesToEgp : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE [Products] SET [Price] = [Price] * 50;
                UPDATE [OrderDetails] SET [Price] = [Price] * 50;
                UPDATE [Orders] SET [TotalAmount] = [TotalAmount] * 50;
                UPDATE [Payments] SET [Amount] = [Amount] * 50;

                UPDATE [Products]
                SET [Name] = N'Apple iPhone 13',
                    [Description] = N'Apple iPhone smartphone with a dual-camera system'
                WHERE [SKU] = N'MOB-001';

                UPDATE [Products]
                SET [Name] = N'Samsung Galaxy S23 Ultra',
                    [Description] = N'Samsung Galaxy smartphone with a multi-camera system',
                    [ImageUrl] = N'/images/OIP (3).jpeg'
                WHERE [SKU] = N'MOB-002';

                UPDATE [Products]
                SET [Name] = N'Logitech Gaming Mouse',
                    [Description] = N'Logitech gaming mouse with RGB lighting'
                WHERE [SKU] = N'MOU-001';

                UPDATE [Products]
                SET [Name] = N'HP Gaming Laptop',
                    [Description] = N'HP laptop for high-performance gaming'
                WHERE [SKU] = N'LAP-002';

                UPDATE [Products]
                SET [Name] = N'Logitech Wireless Keyboard & Mouse Combo',
                    [Description] = N'Logitech wireless keyboard and mouse combo'
                WHERE [SKU] = N'KEY-001';

                UPDATE [Products]
                SET [Name] = N'Logitech Keyboard & Mouse Combo',
                    [Description] = N'Logitech keyboard and mouse combo'
                WHERE [SKU] = N'KEY-002';

                UPDATE [Products]
                SET [Name] = N'Logitech Wireless Mouse',
                    [Description] = N'Silent Logitech wireless mouse'
                WHERE [SKU] = N'MOU-002';
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE [Products] SET [Price] = [Price] / 50;
                UPDATE [OrderDetails] SET [Price] = [Price] / 50;
                UPDATE [Orders] SET [TotalAmount] = [TotalAmount] / 50;
                UPDATE [Payments] SET [Amount] = [Amount] / 50;

                UPDATE [Products]
                SET [Name] = N'Smartphone Pro',
                    [Description] = N'Premium smartphone with advanced camera'
                WHERE [SKU] = N'MOB-001';

                UPDATE [Products]
                SET [Name] = N'Smartphone Lite',
                    [Description] = N'Affordable everyday smartphone',
                    [ImageUrl] = N'/images/OIP.jpeg'
                WHERE [SKU] = N'MOB-002';

                UPDATE [Products]
                SET [Name] = N'Gaming Mouse',
                    [Description] = N'Precision gaming mouse with RGB lighting'
                WHERE [SKU] = N'MOU-001';

                UPDATE [Products]
                SET [Name] = N'Gaming Laptop',
                    [Description] = N'High-performance laptop for gaming'
                WHERE [SKU] = N'LAP-002';

                UPDATE [Products]
                SET [Name] = N'Mechanical Keyboard',
                    [Description] = N'RGB mechanical gaming keyboard'
                WHERE [SKU] = N'KEY-001';

                UPDATE [Products]
                SET [Name] = N'Wireless Keyboard',
                    [Description] = N'Compact wireless keyboard'
                WHERE [SKU] = N'KEY-002';

                UPDATE [Products]
                SET [Name] = N'Wireless Mouse',
                    [Description] = N'Silent wireless mouse'
                WHERE [SKU] = N'MOU-002';
                """);
        }
    }
}
