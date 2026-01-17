using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wx1.Unicorn.Api.Gateway.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddLocationMeetings : Migration
    {
        private static readonly string[] columns = new[] { "CreatedAt", "EndDate", "StartDate" };

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "MeetingIds", schema: "Gateway", table: "Locations");

            migrationBuilder.CreateTable(
                name: "LocationMeetings",
                schema: "Gateway",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LocationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MeetingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationMeetings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LocationMeetings_Locations_LocationId",
                        column: x => x.LocationId,
                        principalSchema: "Gateway",
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000001",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAECXW9AFx0KN9K+pngX+dYMw4BSqEuz2/hmBZXhn6LH8hpoZ/F3NWQ98o1rzYkjVxxQ=="
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "ClassificationClearances",
                keyColumn: "Id",
                keyValue: new Guid("91919191-9191-9191-9191-919191919101"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6778)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "ClassificationClearances",
                keyColumn: "Id",
                keyValue: new Guid("91919191-9191-9191-9191-919191919102"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6780)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "ClassificationClearances",
                keyColumn: "Id",
                keyValue: new Guid("91919191-9191-9191-9191-919191919103"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6783)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "ClassificationClearances",
                keyColumn: "Id",
                keyValue: new Guid("91919191-9191-9191-9191-919191919104"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6785)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "ClassificationClearances",
                keyColumn: "Id",
                keyValue: new Guid("91919191-9191-9191-9191-919191919105"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6788)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "ClassificationClearances",
                keyColumn: "Id",
                keyValue: new Guid("91919191-9191-9191-9191-919191919106"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6790)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Encounters",
                keyColumn: "Id",
                keyValue: new Guid("12121212-1212-1212-1212-121212121201"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6796)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Encounters",
                keyColumn: "Id",
                keyValue: new Guid("12121212-1212-1212-1212-121212121202"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6799)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101001"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6559)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101002"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6569)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101003"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6695)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101004"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6698)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101005"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6701)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("40404040-4040-4040-4040-404040404001"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6729)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("40404040-4040-4040-4040-404040404002"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6730)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("40404040-4040-4040-4040-404040404003"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6732)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("40404040-4040-4040-4040-404040404004"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6733)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("40404040-4040-4040-4040-404040404005"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6735)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("40404040-4040-4040-4040-404040404006"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6736)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticTypes",
                keyColumn: "Id",
                keyValue: new Guid("20202020-2020-2020-2020-202020202001"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6706)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticTypes",
                keyColumn: "Id",
                keyValue: new Guid("20202020-2020-2020-2020-202020202002"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6707)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticTypes",
                keyColumn: "Id",
                keyValue: new Guid("20202020-2020-2020-2020-202020202003"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6709)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticTypes",
                keyColumn: "Id",
                keyValue: new Guid("20202020-2020-2020-2020-202020202004"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6710)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Logistics",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141401"),
                columns: columns,
                values: new object[]
                {
                    new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6911),
                    new DateTime(2026, 1, 19, 15, 39, 25, 423, DateTimeKind.Local).AddTicks(6899),
                    new DateTime(2026, 1, 18, 15, 39, 25, 423, DateTimeKind.Local).AddTicks(6807),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Logistics",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141402"),
                columns: columns,
                values: new object[]
                {
                    new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6923),
                    new DateTime(2026, 1, 22, 15, 39, 25, 423, DateTimeKind.Local).AddTicks(6916),
                    new DateTime(2026, 1, 20, 15, 39, 25, 423, DateTimeKind.Local).AddTicks(6913),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Logistics",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141403"),
                columns: columnsArray,
                values: new object[]
                {
                    new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6934),
                    new DateTime(2026, 1, 19, 15, 39, 25, 423, DateTimeKind.Local).AddTicks(6927),
                    new DateTime(2026, 1, 19, 15, 39, 25, 423, DateTimeKind.Local).AddTicks(6925),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Logistics",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141404"),
                columns: columnsArray,
                values: new object[]
                {
                    new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6944),
                    new DateTime(2026, 1, 21, 15, 39, 25, 423, DateTimeKind.Local).AddTicks(6937),
                    new DateTime(2026, 1, 21, 15, 39, 25, 423, DateTimeKind.Local).AddTicks(6935),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Logistics",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141405"),
                columns: columnsArray0,
                values: new object[]
                {
                    new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6954),
                    new DateTime(2026, 1, 22, 15, 39, 25, 423, DateTimeKind.Local).AddTicks(6947),
                    new DateTime(2026, 1, 22, 15, 39, 25, 423, DateTimeKind.Local).AddTicks(6945),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Logistics",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141406"),
                columns: columnsArray0,
                values: new object[]
                {
                    new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6964),
                    new DateTime(2026, 1, 23, 15, 39, 25, 423, DateTimeKind.Local).AddTicks(6957),
                    new DateTime(2026, 1, 23, 15, 39, 25, 423, DateTimeKind.Local).AddTicks(6955),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303001"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6716)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303002"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6717)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303003"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6719)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303004"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6720)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303005"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6721)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303006"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6723)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303007"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6724)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "MeetingAttendees",
                keyColumn: "Id",
                keyValue: new Guid("50505050-5050-5050-5050-505050505001"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6745)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "MeetingAttendees",
                keyColumn: "Id",
                keyValue: new Guid("50505050-5050-5050-5050-505050505002"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6748)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "MeetingAttendees",
                keyColumn: "Id",
                keyValue: new Guid("50505050-5050-5050-5050-505050505003"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6751)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "MeetingHosts",
                keyColumn: "Id",
                keyValue: new Guid("70707070-7070-7070-7070-707070707001"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6758)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "MeetingHosts",
                keyColumn: "Id",
                keyValue: new Guid("70707070-7070-7070-7070-707070707002"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6760)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "PersonProjects",
                keyColumn: "Id",
                keyValue: new Guid("80808080-8080-8080-8080-808080808001"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6767)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "PersonProjects",
                keyColumn: "Id",
                keyValue: new Guid("80808080-8080-8080-8080-808080808002"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6770)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "PersonProjects",
                keyColumn: "Id",
                keyValue: new Guid("80808080-8080-8080-8080-808080808003"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 17, 14, 39, 25, 423, DateTimeKind.Utc).AddTicks(6772)
            );

            migrationBuilder.CreateIndex(
                name: "IX_LocationMeetings_LocationId",
                schema: "Gateway",
                table: "LocationMeetings",
                column: "LocationId"
            );
        }

        private static readonly string[] columns = new[] { "CreatedAt", "MeetingIds" };
        private static readonly string[] columnsArray = new[]
        {
            "CreatedAt",
            "EndDate",
            "StartDate",
        };
        private static readonly string[] columnsArray0 = new[]
        {
            "CreatedAt",
            "EndDate",
            "StartDate",
        };
        private static readonly string[] columnsArray1 = new[] { "CreatedAt", "MeetingIds" };
        private static readonly string[] columnsArray2 = new[] { "CreatedAt", "MeetingIds" };
        private static readonly string[] columnsArray3 = new[]
        {
            "CreatedAt",
            "EndDate",
            "StartDate",
        };
        private static readonly string[] columnsArray4 = new[]
        {
            "CreatedAt",
            "EndDate",
            "StartDate",
        };
        private static readonly string[] columnsArray5 = new[]
        {
            "CreatedAt",
            "EndDate",
            "StartDate",
        };

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "LocationMeetings", schema: "Gateway");

            migrationBuilder.AddColumn<string>(
                name: "MeetingIds",
                schema: "Gateway",
                table: "Locations",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000001",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJvXszCdmx9n/coQfrTWXDaegEEtvyeqGdZJNnKDoqvy0JEjZU5s+feKdEN8P1HKfg=="
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "ClassificationClearances",
                keyColumn: "Id",
                keyValue: new Guid("91919191-9191-9191-9191-919191919101"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8445)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "ClassificationClearances",
                keyColumn: "Id",
                keyValue: new Guid("91919191-9191-9191-9191-919191919102"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8447)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "ClassificationClearances",
                keyColumn: "Id",
                keyValue: new Guid("91919191-9191-9191-9191-919191919103"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8449)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "ClassificationClearances",
                keyColumn: "Id",
                keyValue: new Guid("91919191-9191-9191-9191-919191919104"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8452)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "ClassificationClearances",
                keyColumn: "Id",
                keyValue: new Guid("91919191-9191-9191-9191-919191919105"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8454)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "ClassificationClearances",
                keyColumn: "Id",
                keyValue: new Guid("91919191-9191-9191-9191-919191919106"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8457)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Encounters",
                keyColumn: "Id",
                keyValue: new Guid("12121212-1212-1212-1212-121212121201"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8461)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Encounters",
                keyColumn: "Id",
                keyValue: new Guid("12121212-1212-1212-1212-121212121202"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8463)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101001"),
                columns: columns,
                values: new object[]
                {
                    new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8350),
                    "[]",
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101002"),
                columns: columns,
                values: new object[]
                {
                    new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8360),
                    "[]",
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101003"),
                columns: columnsArray1,
                values: new object[]
                {
                    new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8363),
                    "[]",
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101004"),
                columns: columnsArray1,
                values: new object[]
                {
                    new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8367),
                    "[]",
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101005"),
                columns: columnsArray2,
                values: new object[]
                {
                    new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8370),
                    "[]",
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("40404040-4040-4040-4040-404040404001"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8401)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("40404040-4040-4040-4040-404040404002"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8402)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("40404040-4040-4040-4040-404040404003"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8404)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("40404040-4040-4040-4040-404040404004"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8405)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("40404040-4040-4040-4040-404040404005"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8407)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("40404040-4040-4040-4040-404040404006"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8408)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticTypes",
                keyColumn: "Id",
                keyValue: new Guid("20202020-2020-2020-2020-202020202001"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8375)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticTypes",
                keyColumn: "Id",
                keyValue: new Guid("20202020-2020-2020-2020-202020202002"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8377)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticTypes",
                keyColumn: "Id",
                keyValue: new Guid("20202020-2020-2020-2020-202020202003"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8378)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticTypes",
                keyColumn: "Id",
                keyValue: new Guid("20202020-2020-2020-2020-202020202004"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8380)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Logistics",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141401"),
                columns: columnsArray3,
                values: new object[]
                {
                    new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8532),
                    new DateTime(2026, 1, 4, 18, 35, 50, 260, DateTimeKind.Local).AddTicks(8524),
                    new DateTime(2026, 1, 3, 18, 35, 50, 260, DateTimeKind.Local).AddTicks(8471),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Logistics",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141402"),
                columns: columnsArray3,
                values: new object[]
                {
                    new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8541),
                    new DateTime(2026, 1, 7, 18, 35, 50, 260, DateTimeKind.Local).AddTicks(8536),
                    new DateTime(2026, 1, 5, 18, 35, 50, 260, DateTimeKind.Local).AddTicks(8534),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Logistics",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141403"),
                columns: columnsArray4,
                values: new object[]
                {
                    new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8550),
                    new DateTime(2026, 1, 4, 18, 35, 50, 260, DateTimeKind.Local).AddTicks(8544),
                    new DateTime(2026, 1, 4, 18, 35, 50, 260, DateTimeKind.Local).AddTicks(8542),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Logistics",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141404"),
                columns: columnsArray4,
                values: new object[]
                {
                    new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8559),
                    new DateTime(2026, 1, 6, 18, 35, 50, 260, DateTimeKind.Local).AddTicks(8553),
                    new DateTime(2026, 1, 6, 18, 35, 50, 260, DateTimeKind.Local).AddTicks(8551),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Logistics",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141405"),
                columns: columnsArray5,
                values: new object[]
                {
                    new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8568),
                    new DateTime(2026, 1, 7, 18, 35, 50, 260, DateTimeKind.Local).AddTicks(8562),
                    new DateTime(2026, 1, 7, 18, 35, 50, 260, DateTimeKind.Local).AddTicks(8560),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Logistics",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141406"),
                columns: columnsArray5,
                values: new object[]
                {
                    new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8720),
                    new DateTime(2026, 1, 8, 18, 35, 50, 260, DateTimeKind.Local).AddTicks(8715),
                    new DateTime(2026, 1, 8, 18, 35, 50, 260, DateTimeKind.Local).AddTicks(8712),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303001"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8388)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303002"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8389)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303003"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8391)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303004"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8392)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303005"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8394)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303006"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8396)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303007"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8397)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "MeetingAttendees",
                keyColumn: "Id",
                keyValue: new Guid("50505050-5050-5050-5050-505050505001"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8417)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "MeetingAttendees",
                keyColumn: "Id",
                keyValue: new Guid("50505050-5050-5050-5050-505050505002"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8420)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "MeetingAttendees",
                keyColumn: "Id",
                keyValue: new Guid("50505050-5050-5050-5050-505050505003"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8423)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "MeetingHosts",
                keyColumn: "Id",
                keyValue: new Guid("70707070-7070-7070-7070-707070707001"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8428)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "MeetingHosts",
                keyColumn: "Id",
                keyValue: new Guid("70707070-7070-7070-7070-707070707002"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8431)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "PersonProjects",
                keyColumn: "Id",
                keyValue: new Guid("80808080-8080-8080-8080-808080808001"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8435)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "PersonProjects",
                keyColumn: "Id",
                keyValue: new Guid("80808080-8080-8080-8080-808080808002"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8437)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "PersonProjects",
                keyColumn: "Id",
                keyValue: new Guid("80808080-8080-8080-8080-808080808003"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8440)
            );
        }
    }
}
