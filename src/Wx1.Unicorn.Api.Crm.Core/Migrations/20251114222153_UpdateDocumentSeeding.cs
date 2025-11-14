using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wx1.Unicorn.Api.Crm.Core.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDocumentSeeding : Migration
    {
        private static readonly string[] columns = new[] { "ContentType", "CreatedAt", "Name" };

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                schema: "CRM",
                table: "Documents",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "CRM",
                table: "Documents",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Amenities",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777001"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3061)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Amenities",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777002"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3062)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Amenities",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777003"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3188)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Amenities",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777004"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3190)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Amenities",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777005"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3191)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Amenities",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777006"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3193)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Amenities",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777008"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3194)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000001",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEHDIaX3qSHoY8eDucQkVNn5cXPHpP/iMx2KuKmop/L+tp5FGGjpJmboezdBBroRKkw=="
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000002",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAELiVW47Z5tp0Nz6XNu1y2MF01twFxqMWsR8Un/+1uGR9kHE9ZOQGxZ4TNHr6v8gIsg=="
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "ClearanceLevels",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333001"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3028)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "ClearanceLevels",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333002"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3029)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "ClearanceLevels",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333003"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3031)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "ClearanceLevels",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333004"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3032)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "ClearanceLevels",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333005"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3034)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "ClearanceLevels",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333006"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3035)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111001"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3001)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111002"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3008)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111003"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3009)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111004"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3011)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111005"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3013)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb001"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3423)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb002"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3426)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb003"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3431)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb004"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3434)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb005"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3437)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb006"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3441)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "DocumentTypes",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444001"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3038)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "DocumentTypes",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444002"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3040)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "DocumentTypes",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444003"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3041)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "DocumentTypes",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444004"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3043)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "DocumentTypes",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444005"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3044)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Documents",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeee01"),
                columns: columns,
                values: new object[]
                {
                    "image/jpeg",
                    new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3522),
                    "Passport",
                }
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Documents",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeee02"),
                columns: columns,
                values: new object[]
                {
                    "image/jpeg",
                    new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3525),
                    "id-card",
                }
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Histories",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffff01"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3532)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Histories",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffff02"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3536)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Histories",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffff03"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3539)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "HistoryTypes",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555001"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3047)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "HistoryTypes",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555002"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3049)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "HistoryTypes",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555003"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3050)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "InsightTypes",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666001"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3053)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "InsightTypes",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666002"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3055)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "InsightTypes",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666003"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3056)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "InsightTypes",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666004"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3058)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Insights",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101001"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3544)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Insights",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101002"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3546)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Insights",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101003"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3549)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Insights",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101004"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3551)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "LicensePlates",
                keyColumn: "Id",
                keyValue: new Guid("12121212-1212-1212-1212-121212121201"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3555)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "LicensePlates",
                keyColumn: "Id",
                keyValue: new Guid("12121212-1212-1212-1212-121212121202"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3556)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "LicensePlates",
                keyColumn: "Id",
                keyValue: new Guid("12121212-1212-1212-1212-121212121203"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3558)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "OrganisationTypes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222001"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3018)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "OrganisationTypes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222002"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3019)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "OrganisationTypes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222003"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3022)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "OrganisationTypes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222004"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3024)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Organisations",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999001"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3387)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Organisations",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999002"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3390)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Organisations",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999003"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3393)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Organisations",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999004"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3396)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Organisations",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999005"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3398)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "People",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3467)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "People",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3473)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "People",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccc03"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3479)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "People",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccc04"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3484)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "People",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccc05"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3489)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "People",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccc06"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3500)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "PointsOfContact",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddd01"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3506)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "PointsOfContact",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddd02"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3508)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "PointsOfContact",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddd03"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3511)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "PointsOfContact",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddd04"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3513)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "PointsOfContact",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddd05"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3515)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "PointsOfContact",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddd06"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3517)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Positions",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888001"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3199)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Positions",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888002"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3200)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Positions",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888003"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3201)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Positions",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888004"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3203)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Relations",
                keyColumn: "Id",
                keyValue: new Guid("13131313-1313-1313-1313-131313131301"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3588)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Relations",
                keyColumn: "Id",
                keyValue: new Guid("13131313-1313-1313-1313-131313131302"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3591)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Relations",
                keyColumn: "Id",
                keyValue: new Guid("13131313-1313-1313-1313-131313131303"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3593)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Relations",
                keyColumn: "Id",
                keyValue: new Guid("13131313-1313-1313-1313-131313131304"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3595)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Relations",
                keyColumn: "Id",
                keyValue: new Guid("13131313-1313-1313-1313-131313131305"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3597)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Relations",
                keyColumn: "Id",
                keyValue: new Guid("13131313-1313-1313-1313-131313131306"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3600)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Relations",
                keyColumn: "Id",
                keyValue: new Guid("13131313-1313-1313-1313-131313131307"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3602)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Relations",
                keyColumn: "Id",
                keyValue: new Guid("13131313-1313-1313-1313-131313131308"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3605)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Relations",
                keyColumn: "Id",
                keyValue: new Guid("13131313-1313-1313-1313-131313131309"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3607)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Relations",
                keyColumn: "Id",
                keyValue: new Guid("13131313-1313-1313-1313-131313131310"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3609)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Services",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3404)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Services",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3410)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Services",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa003"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3414)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Services",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa004"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 14, 22, 21, 52, 324, DateTimeKind.Utc).AddTicks(3417)
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "ContentType", schema: "CRM", table: "Documents");

            migrationBuilder.DropColumn(name: "Name", schema: "CRM", table: "Documents");

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Amenities",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777001"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7205)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Amenities",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777002"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7206)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Amenities",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777003"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7221)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Amenities",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777004"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7222)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Amenities",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777005"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7224)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Amenities",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777006"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7225)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Amenities",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777008"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7226)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000001",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEK2Dp7dtFOQAN901yQCi5A9b8wp8lMD/xgfpyicqsAatU9EBdq/krgnxuTwN/VlhkA=="
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000002",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAECpE6P4y+hKSI0dCTN3Te27SdkVXz6uWBvy48N4tlMIwWyWzCkBGERqOUagIcx2t2g=="
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "ClearanceLevels",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333001"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7164)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "ClearanceLevels",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333002"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7165)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "ClearanceLevels",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333003"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7166)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "ClearanceLevels",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333004"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7168)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "ClearanceLevels",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333005"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7169)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "ClearanceLevels",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333006"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7170)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111001"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7139)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111002"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7143)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111003"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7148)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111004"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7149)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111005"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7151)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb001"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7282)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb002"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7285)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb003"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7364)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb004"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7366)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb005"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7369)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb006"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7371)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "DocumentTypes",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444001"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7176)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "DocumentTypes",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444002"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7177)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "DocumentTypes",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444003"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7179)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "DocumentTypes",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444004"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7180)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "DocumentTypes",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444005"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7182)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Documents",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeee01"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7464)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Documents",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeee02"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7466)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Histories",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffff01"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7476)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Histories",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffff02"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7481)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Histories",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffff03"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7484)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "HistoryTypes",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555001"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7187)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "HistoryTypes",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555002"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7188)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "HistoryTypes",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555003"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7190)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "InsightTypes",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666001"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7197)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "InsightTypes",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666002"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7199)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "InsightTypes",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666003"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7200)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "InsightTypes",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666004"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7202)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Insights",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101001"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7491)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Insights",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101002"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7494)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Insights",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101003"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7496)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Insights",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101004"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7499)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "LicensePlates",
                keyColumn: "Id",
                keyValue: new Guid("12121212-1212-1212-1212-121212121201"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7504)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "LicensePlates",
                keyColumn: "Id",
                keyValue: new Guid("12121212-1212-1212-1212-121212121202"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7505)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "LicensePlates",
                keyColumn: "Id",
                keyValue: new Guid("12121212-1212-1212-1212-121212121203"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7506)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "OrganisationTypes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222001"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7155)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "OrganisationTypes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222002"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7157)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "OrganisationTypes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222003"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7158)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "OrganisationTypes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222004"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7160)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Organisations",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999001"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7243)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Organisations",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999002"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7246)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Organisations",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999003"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7249)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Organisations",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999004"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7252)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Organisations",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999005"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7254)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "People",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7399)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "People",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7405)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "People",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccc03"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7414)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "People",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccc04"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7423)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "People",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccc05"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7428)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "People",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccc06"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7434)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "PointsOfContact",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddd01"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7444)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "PointsOfContact",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddd02"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7446)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "PointsOfContact",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddd03"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7450)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "PointsOfContact",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddd04"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7452)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "PointsOfContact",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddd05"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7454)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "PointsOfContact",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddd06"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7456)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Positions",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888001"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7231)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Positions",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888002"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7232)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Positions",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888003"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7233)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Positions",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888004"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7235)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Relations",
                keyColumn: "Id",
                keyValue: new Guid("13131313-1313-1313-1313-131313131301"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7512)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Relations",
                keyColumn: "Id",
                keyValue: new Guid("13131313-1313-1313-1313-131313131302"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7514)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Relations",
                keyColumn: "Id",
                keyValue: new Guid("13131313-1313-1313-1313-131313131303"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7517)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Relations",
                keyColumn: "Id",
                keyValue: new Guid("13131313-1313-1313-1313-131313131304"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7519)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Relations",
                keyColumn: "Id",
                keyValue: new Guid("13131313-1313-1313-1313-131313131305"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7522)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Relations",
                keyColumn: "Id",
                keyValue: new Guid("13131313-1313-1313-1313-131313131306"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7524)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Relations",
                keyColumn: "Id",
                keyValue: new Guid("13131313-1313-1313-1313-131313131307"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7527)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Relations",
                keyColumn: "Id",
                keyValue: new Guid("13131313-1313-1313-1313-131313131308"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7529)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Relations",
                keyColumn: "Id",
                keyValue: new Guid("13131313-1313-1313-1313-131313131309"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7531)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Relations",
                keyColumn: "Id",
                keyValue: new Guid("13131313-1313-1313-1313-131313131310"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7534)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Services",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7265)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Services",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7267)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Services",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa003"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7270)
            );

            migrationBuilder.UpdateData(
                schema: "CRM",
                table: "Services",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa004"),
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 17, 28, 16, 506, DateTimeKind.Utc).AddTicks(7272)
            );
        }
    }
}
