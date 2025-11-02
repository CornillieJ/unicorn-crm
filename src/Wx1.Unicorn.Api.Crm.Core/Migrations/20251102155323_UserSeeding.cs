using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Wx1.Unicorn.Api.Crm.Core.Migrations
{
    /// <inheritdoc />
    public partial class UserSeeding : Migration
    {
        private static readonly string[] columns = new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" };

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "CRM",
                table: "AspNetRoles",
                columns: columns,
                values: new object[,]
                {
                    {
                        "00000000-0000-0000-0000-000000000001",
                        "eca4c473-c961-471a-a34f-ecc02657d888",
                        "Admin",
                        "ADMIN",
                    },
                    {
                        "00000000-0000-0000-0000-000000000002",
                        "d0ddbe4d-c7f3-4462-87cd-c08897991ebb",
                        "User",
                        "USER",
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "AspNetUsers",
                columns: columnsArray,
                values: new object[,]
                {
                    {
                        "00000000-0000-0000-0000-000000000001",
                        0,
                        "6c42ag5f-4df6-4e9e-afd5-98884a8b7c4d",
                        "admin@howest.be",
                        true,
                        false,
                        null,
                        "ADMIN@HOWEST.BE",
                        "ADMIN",
                        "AQAAAAIAAYagAAAAEIzZeW+0EvI5PuD8aBxLd5PDjE6VJTolHTppsTdQnFbtJaCKgXExjvRBEsnKtZlKQw==",
                        null,
                        false,
                        "MQJ6FFIGKZG6HDXPLT2ZKZ7RY9AK1LMN",
                        false,
                        "admin",
                    },
                    {
                        "00000000-0000-0000-0000-000000000002",
                        0,
                        "6c42ag5f-4df6-4e9e-afd5-98884a8b7c4d",
                        "user@howest.be",
                        true,
                        false,
                        null,
                        "USER@HOWEST.BE",
                        "USER",
                        "AQAAAAIAAYagAAAAENzqH4w9q+aqeUP6pmJCaWW5TpEcxtPkVkyQn9XrVXTf87gcef+/fLp/ZiKQmHRUaA==",
                        null,
                        false,
                        "MQJ6FFIGKZG6HDXPLT2ZKZ7RY9AK1LMN",
                        false,
                        "user",
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "AspNetUserRoles",
                columns: columnsArray0,
                values: new object[,]
                {
                    {
                        "00000000-0000-0000-0000-000000000001",
                        "00000000-0000-0000-0000-000000000001",
                    },
                    {
                        "00000000-0000-0000-0000-000000000002",
                        "00000000-0000-0000-0000-000000000002",
                    },
                }
            );
        }

        private static readonly string[] keyColumns = new[] { "RoleId", "UserId" };
        private static readonly string[] columnsArray = new[]
                {
                    "Id",
                    "AccessFailedCount",
                    "ConcurrencyStamp",
                    "Email",
                    "EmailConfirmed",
                    "LockoutEnabled",
                    "LockoutEnd",
                    "NormalizedEmail",
                    "NormalizedUserName",
                    "PasswordHash",
                    "PhoneNumber",
                    "PhoneNumberConfirmed",
                    "SecurityStamp",
                    "TwoFactorEnabled",
                    "UserName",
                };
        private static readonly string[] columnsArray0 = new[] { "RoleId", "UserId" };

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "CRM",
                table: "AspNetUserRoles",
                keyColumns: keyColumns,
                keyValues: new object[]
                {
                    "00000000-0000-0000-0000-000000000001",
                    "00000000-0000-0000-0000-000000000001",
                }
            );

            migrationBuilder.DeleteData(
                schema: "CRM",
                table: "AspNetUserRoles",
                keyColumns: keyColumns,
                keyValues: new object[]
                {
                    "00000000-0000-0000-0000-000000000002",
                    "00000000-0000-0000-0000-000000000002",
                }
            );

            migrationBuilder.DeleteData(
                schema: "CRM",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000001"
            );

            migrationBuilder.DeleteData(
                schema: "CRM",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000002"
            );

            migrationBuilder.DeleteData(
                schema: "CRM",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000001"
            );

            migrationBuilder.DeleteData(
                schema: "CRM",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000002"
            );
        }
    }
}
