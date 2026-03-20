using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarRentWebApplication.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class TotalPriceRemovefromBookingModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {   
            migrationBuilder.DropColumn(
                name: "TotalPrice",
                table: "Bookings");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "TotalPrice",
                table: "Bookings",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
