using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wx1.Unicorn.Api.Gateway.Core.Migrations
{
    /// <inheritdoc />
    public partial class AlignSeededGuidsWithPm : Migration
    {
        private static readonly string[] columns = new[] { "CreatedAt", "MeetingId" };

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000001",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMzT/g7rlaxeYrpDZ/QB1p1qQKHMK3wkvXGqTBGsCgFDNnJ+/qyr/8U4Iw/HalIr3g=="
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "ClassificationClearances",
                keyColumn: "Id",
                keyValue: new Guid("91919191-9191-9191-9191-919191919101"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(972)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "ClassificationClearances",
                keyColumn: "Id",
                keyValue: new Guid("91919191-9191-9191-9191-919191919102"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(973)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "ClassificationClearances",
                keyColumn: "Id",
                keyValue: new Guid("91919191-9191-9191-9191-919191919103"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(975)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "ClassificationClearances",
                keyColumn: "Id",
                keyValue: new Guid("91919191-9191-9191-9191-919191919104"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(976)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "ClassificationClearances",
                keyColumn: "Id",
                keyValue: new Guid("91919191-9191-9191-9191-919191919105"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(978)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "ClassificationClearances",
                keyColumn: "Id",
                keyValue: new Guid("91919191-9191-9191-9191-919191919106"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(980)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Encounters",
                keyColumn: "Id",
                keyValue: new Guid("12121212-1212-1212-1212-121212121201"),
                columns: columns,
                values: new object[]
                {
                    new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(984),
                    new Guid("ffffffff-9999-9999-9999-999999999001"),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Encounters",
                keyColumn: "Id",
                keyValue: new Guid("12121212-1212-1212-1212-121212121202"),
                columns: columns,
                values: new object[]
                {
                    new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(986),
                    new Guid("ffffffff-9999-9999-9999-999999999002"),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101001"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(905)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101002"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(910)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101003"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(911)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101004"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(913)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101005"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(914)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("40404040-4040-4040-4040-404040404001"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(937)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("40404040-4040-4040-4040-404040404002"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(938)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("40404040-4040-4040-4040-404040404003"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(939)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("40404040-4040-4040-4040-404040404004"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(940)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("40404040-4040-4040-4040-404040404005"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(941)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("40404040-4040-4040-4040-404040404006"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(942)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticTypes",
                keyColumn: "Id",
                keyValue: new Guid("20202020-2020-2020-2020-202020202001"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(918)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticTypes",
                keyColumn: "Id",
                keyValue: new Guid("20202020-2020-2020-2020-202020202002"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(919)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticTypes",
                keyColumn: "Id",
                keyValue: new Guid("20202020-2020-2020-2020-202020202003"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(920)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticTypes",
                keyColumn: "Id",
                keyValue: new Guid("20202020-2020-2020-2020-202020202004"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(921)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Logistics",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141401"),
                columns: columnsArray,
                values: new object[]
                {
                    new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(1046),
                    new DateTime(2026, 1, 20, 18, 15, 1, 745, DateTimeKind.Local).AddTicks(1040),
                    new DateTime(2026, 1, 19, 18, 15, 1, 745, DateTimeKind.Local).AddTicks(990),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Logistics",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141402"),
                columns: columnsArray,
                values: new object[]
                {
                    new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(1051),
                    new DateTime(2026, 1, 23, 18, 15, 1, 745, DateTimeKind.Local).AddTicks(1047),
                    new DateTime(2026, 1, 21, 18, 15, 1, 745, DateTimeKind.Local).AddTicks(1047),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Logistics",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141403"),
                columns: columnsArray0,
                values: new object[]
                {
                    new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(1057),
                    new DateTime(2026, 1, 20, 18, 15, 1, 745, DateTimeKind.Local).AddTicks(1053),
                    new DateTime(2026, 1, 20, 18, 15, 1, 745, DateTimeKind.Local).AddTicks(1052),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Logistics",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141404"),
                columns: columnsArray0,
                values: new object[]
                {
                    new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(1062),
                    new DateTime(2026, 1, 22, 18, 15, 1, 745, DateTimeKind.Local).AddTicks(1059),
                    new DateTime(2026, 1, 22, 18, 15, 1, 745, DateTimeKind.Local).AddTicks(1058),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Logistics",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141405"),
                columns: columnsArray1,
                values: new object[]
                {
                    new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(1068),
                    new DateTime(2026, 1, 23, 18, 15, 1, 745, DateTimeKind.Local).AddTicks(1064),
                    new DateTime(2026, 1, 23, 18, 15, 1, 745, DateTimeKind.Local).AddTicks(1063),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Logistics",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141406"),
                columns: columnsArray1,
                values: new object[]
                {
                    new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(1073),
                    new DateTime(2026, 1, 24, 18, 15, 1, 745, DateTimeKind.Local).AddTicks(1070),
                    new DateTime(2026, 1, 24, 18, 15, 1, 745, DateTimeKind.Local).AddTicks(1069),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303001"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(925)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303002"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(927)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303003"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(928)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303004"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(929)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303005"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(930)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303006"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(931)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303007"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(932)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "MeetingAttendees",
                keyColumn: "Id",
                keyValue: new Guid("50505050-5050-5050-5050-505050505001"),
                columns: columnsArray2,
                values: new object[]
                {
                    new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(948),
                    new Guid("ffffffff-9999-9999-9999-999999999001"),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "MeetingAttendees",
                keyColumn: "Id",
                keyValue: new Guid("50505050-5050-5050-5050-505050505002"),
                columns: columnsArray2,
                values: new object[]
                {
                    new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(950),
                    new Guid("ffffffff-9999-9999-9999-999999999001"),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "MeetingAttendees",
                keyColumn: "Id",
                keyValue: new Guid("50505050-5050-5050-5050-505050505003"),
                columns: columnsArray3,
                values: new object[]
                {
                    new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(952),
                    new Guid("ffffffff-9999-9999-9999-999999999002"),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "MeetingHosts",
                keyColumn: "Id",
                keyValue: new Guid("70707070-7070-7070-7070-707070707001"),
                columns: columnsArray3,
                values: new object[]
                {
                    new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(958),
                    new Guid("ffffffff-9999-9999-9999-999999999001"),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "MeetingHosts",
                keyColumn: "Id",
                keyValue: new Guid("70707070-7070-7070-7070-707070707002"),
                columns: columnsArray4,
                values: new object[]
                {
                    new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(959),
                    new Guid("ffffffff-9999-9999-9999-999999999002"),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "PersonProjects",
                keyColumn: "Id",
                keyValue: new Guid("80808080-8080-8080-8080-808080808001"),
                columns: columnsArray5,
                values: new object[]
                {
                    new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(964),
                    new Guid("dddddddd-7777-7777-7777-777777777001"),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "PersonProjects",
                keyColumn: "Id",
                keyValue: new Guid("80808080-8080-8080-8080-808080808002"),
                columns: columnsArray5,
                values: new object[]
                {
                    new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(965),
                    new Guid("dddddddd-7777-7777-7777-777777777001"),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "PersonProjects",
                keyColumn: "Id",
                keyValue: new Guid("80808080-8080-8080-8080-808080808003"),
                columns: columnsArray6,
                values: new object[]
                {
                    new DateTime(2026, 1, 18, 17, 15, 1, 745, DateTimeKind.Utc).AddTicks(967),
                    new Guid("dddddddd-7777-7777-7777-777777777002"),
                }
            );
        }

        private static readonly string[] columns = new[] { "CreatedAt", "MeetingId" };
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
        private static readonly string[] columnsArray1 = new[]
        {
            "CreatedAt",
            "EndDate",
            "StartDate",
        };
        private static readonly string[] columnsArray2 = new[] { "CreatedAt", "MeetingId" };
        private static readonly string[] columnsArray3 = new[] { "CreatedAt", "MeetingId" };
        private static readonly string[] columnsArray4 = new[] { "CreatedAt", "MeetingId" };
        private static readonly string[] columnsArray5 = new[] { "CreatedAt", "ProjectId" };
        private static readonly string[] columnsArray6 = new[] { "CreatedAt", "ProjectId" };
        private static readonly string[] columnsArray7 = new[]
        {
            "CreatedAt",
            "EndDate",
            "StartDate",
        };
        private static readonly string[] columnsArray8 = new[]
        {
            "CreatedAt",
            "EndDate",
            "StartDate",
        };
        private static readonly string[] columnsArray9 = new[]
        {
            "CreatedAt",
            "EndDate",
            "StartDate",
        };
        private static readonly string[] columnsArray10 = new[] { "CreatedAt", "MeetingId" };
        private static readonly string[] columnsArray11 = new[] { "CreatedAt", "MeetingId" };
        private static readonly string[] columnsArray12 = new[] { "CreatedAt", "ProjectId" };

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                columns: columns,
                values: new object[]
                {
                    new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8461),
                    new Guid("60606060-6060-6060-6060-606060606001"),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Encounters",
                keyColumn: "Id",
                keyValue: new Guid("12121212-1212-1212-1212-121212121202"),
                columns: columns,
                values: new object[]
                {
                    new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8463),
                    new Guid("60606060-6060-6060-6060-606060606002"),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101001"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8350)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101002"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8360)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101003"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8363)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101004"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8367)
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101005"),
                column: "CreatedAt",
                value: new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8370)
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
                columns: columnsArray7,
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
                columns: columnsArray7,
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
                columns: columnsArray8,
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
                columns: columnsArray8,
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
                columns: columnsArray9,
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
                columns: columnsArray9,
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
                columns: columnsArray4,
                values: new object[]
                {
                    new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8417),
                    new Guid("60606060-6060-6060-6060-606060606001"),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "MeetingAttendees",
                keyColumn: "Id",
                keyValue: new Guid("50505050-5050-5050-5050-505050505002"),
                columns: columnsArray10,
                values: new object[]
                {
                    new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8420),
                    new Guid("60606060-6060-6060-6060-606060606001"),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "MeetingAttendees",
                keyColumn: "Id",
                keyValue: new Guid("50505050-5050-5050-5050-505050505003"),
                columns: columnsArray10,
                values: new object[]
                {
                    new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8423),
                    new Guid("60606060-6060-6060-6060-606060606002"),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "MeetingHosts",
                keyColumn: "Id",
                keyValue: new Guid("70707070-7070-7070-7070-707070707001"),
                columns: columnsArray11,
                values: new object[]
                {
                    new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8428),
                    new Guid("60606060-6060-6060-6060-606060606001"),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "MeetingHosts",
                keyColumn: "Id",
                keyValue: new Guid("70707070-7070-7070-7070-707070707002"),
                columns: columnsArray11,
                values: new object[]
                {
                    new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8431),
                    new Guid("60606060-6060-6060-6060-606060606002"),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "PersonProjects",
                keyColumn: "Id",
                keyValue: new Guid("80808080-8080-8080-8080-808080808001"),
                columns: columnsArray6,
                values: new object[]
                {
                    new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8435),
                    new Guid("90909090-9090-9090-9090-909090909001"),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "PersonProjects",
                keyColumn: "Id",
                keyValue: new Guid("80808080-8080-8080-8080-808080808002"),
                columns: columnsArray12,
                values: new object[]
                {
                    new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8437),
                    new Guid("90909090-9090-9090-9090-909090909001"),
                }
            );

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "PersonProjects",
                keyColumn: "Id",
                keyValue: new Guid("80808080-8080-8080-8080-808080808003"),
                columns: columnsArray12,
                values: new object[]
                {
                    new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8440),
                    new Guid("90909090-9090-9090-9090-909090909002"),
                }
            );
        }
    }
}
