using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wx1.Unicorn.Api.Pm.Core.Migrations
{
    /// <inheritdoc />
    public partial class UpdateConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000001",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKZ/YvXHHtH2ecXLzms//IvpJX1BlKnJKcjV9ruipZQI+NmNq/REzbdQycLu3GYJbg=="
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000001",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEM2QVGQXHFqCO1n4ZlrsKfsdVhf36DBqPNzV0vx7VBejj3zq0iMeoFDJAitT6WSyyw=="
            );
        }
    }
}
