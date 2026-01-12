using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Wx1.Unicorn.Api.Pm.Core.Migrations
{
    /// <inheritdoc />
    public partial class RemoveProjectStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Projects_ProjectStatuses_ProjectStatusId",
                schema: "Pm",
                table: "Projects"
            );

            migrationBuilder.DropTable(name: "ProjectStatuses", schema: "Pm");

            migrationBuilder.DropIndex(
                name: "IX_Projects_ProjectStatusId",
                schema: "Pm",
                table: "Projects"
            );

            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000001",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEE/EjWLm494nMTIPxiUd7JXjh5M4kJUozNDzV41c5f1dwZZn1RwxDniz8vbegk6AQw=="
            );

            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000002",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEHWLWHYxJlxvW+GpU23B0fQJ1BG5eHVrlBwRihhjut2kA2qKjlxcPZ65fv35smlwjA=="
            );

            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "Projects",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-7777-7777-7777-777777777001"),
                column: "ProjectStatusId",
                value: new Guid("00000000-0000-0000-0000-000000000000")
            );

            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "Projects",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-7777-7777-7777-777777777002"),
                column: "ProjectStatusId",
                value: new Guid("00000000-0000-0000-0000-000000000000")
            );

            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "Projects",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-7777-7777-7777-777777777003"),
                column: "ProjectStatusId",
                value: new Guid("00000000-0000-0000-0000-000000000000")
            );
        }

        private static readonly string[] columns = new[]
                {
                    "Id",
                    "CreatedAt",
                    "DeletedAt",
                    "Description",
                    "Name",
                    "UpdatedAt",
                };

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProjectStatuses",
                schema: "Pm",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Description = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
                        nullable: true
                    ),
                    Name = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectStatuses", x => x.Id);
                }
            );

            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000001",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEIu/xfnazM9e6/pxwaP4J9ZxZkHhEAHDZ8ZzZRdjbUQXjQbkGs4uEenrUTgjRATF3g=="
            );

            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000002",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMyuhQ0GuX0/ezuU5mPGIsYEGB3O21tUyNm4OJPyMavhfDUDlAtYpN/O4iDjwvsitQ=="
            );

            migrationBuilder.InsertData(
                schema: "Pm",
                table: "ProjectStatuses",
                columns: columns,
                values: new object[,]
                {
                    {
                        new Guid("66666666-ffff-ffff-ffff-fffffffff001"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Voorstel voor project",
                        "Voorstel",
                        null,
                    },
                    {
                        new Guid("66666666-ffff-ffff-ffff-fffffffff002"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Project is ingepland",
                        "Gepland",
                        null,
                    },
                    {
                        new Guid("66666666-ffff-ffff-ffff-fffffffff003"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Project loopt",
                        "Aan de gang",
                        null,
                    },
                    {
                        new Guid("66666666-ffff-ffff-ffff-fffffffff004"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Project afgerond",
                        "Afgehandeld",
                        null,
                    },
                }
            );

            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "Projects",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-7777-7777-7777-777777777001"),
                column: "ProjectStatusId",
                value: new Guid("66666666-ffff-ffff-ffff-fffffffff003")
            );

            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "Projects",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-7777-7777-7777-777777777002"),
                column: "ProjectStatusId",
                value: new Guid("66666666-ffff-ffff-ffff-fffffffff002")
            );

            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "Projects",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-7777-7777-7777-777777777003"),
                column: "ProjectStatusId",
                value: new Guid("66666666-ffff-ffff-ffff-fffffffff001")
            );

            migrationBuilder.CreateIndex(
                name: "IX_Projects_ProjectStatusId",
                schema: "Pm",
                table: "Projects",
                column: "ProjectStatusId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_ProjectStatuses_ProjectStatusId",
                schema: "Pm",
                table: "Projects",
                column: "ProjectStatusId",
                principalSchema: "Pm",
                principalTable: "ProjectStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );
        }
    }
}
