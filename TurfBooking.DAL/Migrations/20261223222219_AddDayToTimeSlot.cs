using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TurfBooking.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddDayToTimeSlot : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Day",
                table: "TimeSlots",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Day",
                table: "TimeSlots");
        }
    }
}
