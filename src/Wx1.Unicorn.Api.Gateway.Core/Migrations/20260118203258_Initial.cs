using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Wx1.Unicorn.Api.Gateway.Core.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        private static readonly string[] columns = new[]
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
        private static readonly string[] columnsArray = new[]
                {
                    "Id",
                    "ClassificationId",
                    "ClearanceId",
                    "CreatedAt",
                    "DeletedAt",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray0 = new[]
                {
                    "Id",
                    "CreatedAt",
                    "DeletedAt",
                    "MeetingId",
                    "RelationId",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray1 = new[]
                {
                    "Id",
                    "City",
                    "CreatedAt",
                    "DeletedAt",
                    "Latitude",
                    "Longitude",
                    "Name",
                    "Number",
                    "PostalCode",
                    "Street",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray2 = new[]
                {
                    "Id",
                    "CreatedAt",
                    "DeletedAt",
                    "Description",
                    "Name",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray3 = new[] { "Id", "CreatedAt", "DeletedAt", "Name", "UpdatedAt" };
        private static readonly string[] columnsArray4 = new[]
                {
                    "Id",
                    "CreatedAt",
                    "DeletedAt",
                    "MeetingId",
                    "PersonId",
                    "PositionId",
                    "SeatNumber",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray5 = new[]
                {
                    "Id",
                    "CreatedAt",
                    "DeletedAt",
                    "MeetingId",
                    "OrganisationId",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray6 = new[]
                {
                    "Id",
                    "CreatedAt",
                    "DeletedAt",
                    "PersonId",
                    "ProjectId",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray7 = new[]
                {
                    "Id",
                    "CreatedAt",
                    "DeletedAt",
                    "Description",
                    "EndDate",
                    "EndLocationId",
                    "ExtraInfo",
                    "LogisticSecurityLevelId",
                    "Price",
                    "ProgressStatusId",
                    "SecurityLevelId",
                    "ServiceId",
                    "StartDate",
                    "StartLocationId",
                    "TypeId",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray8 = new[] { "AttendeesId", "LogisticsId" };

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(name: "Gateway");

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                schema: "Gateway",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(256)",
                        maxLength: 256,
                        nullable: true
                    ),
                    NormalizedName = table.Column<string>(
                        type: "nvarchar(256)",
                        maxLength: 256,
                        nullable: true
                    ),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                schema: "Gateway",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Email = table.Column<string>(
                        type: "nvarchar(256)",
                        maxLength: 256,
                        nullable: true
                    ),
                    UserName = table.Column<string>(
                        type: "nvarchar(256)",
                        maxLength: 256,
                        nullable: true
                    ),
                    NormalizedUserName = table.Column<string>(
                        type: "nvarchar(256)",
                        maxLength: 256,
                        nullable: true
                    ),
                    NormalizedEmail = table.Column<string>(
                        type: "nvarchar(256)",
                        maxLength: 256,
                        nullable: true
                    ),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(
                        type: "datetimeoffset",
                        nullable: true
                    ),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "ClassificationClearances",
                schema: "Gateway",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClearanceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClassificationId = table.Column<Guid>(
                        type: "uniqueidentifier",
                        nullable: false
                    ),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassificationClearances", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "Encounters",
                schema: "Gateway",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RelationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MeetingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Encounters", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "Locations",
                schema: "Gateway",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(200)",
                        maxLength: 200,
                        nullable: true
                    ),
                    Street = table.Column<string>(
                        type: "nvarchar(200)",
                        maxLength: 200,
                        nullable: true
                    ),
                    Number = table.Column<string>(
                        type: "nvarchar(20)",
                        maxLength: 20,
                        nullable: true
                    ),
                    City = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: true
                    ),
                    PostalCode = table.Column<string>(
                        type: "nvarchar(20)",
                        maxLength: 20,
                        nullable: true
                    ),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Locations", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "LogisticSecurityLevels",
                schema: "Gateway",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: true
                    ),
                    Description = table.Column<string>(
                        type: "nvarchar(200)",
                        maxLength: 200,
                        nullable: true
                    ),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LogisticSecurityLevels", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "LogisticsProgressStatuses",
                schema: "Gateway",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: true
                    ),
                    Description = table.Column<string>(
                        type: "nvarchar(200)",
                        maxLength: 200,
                        nullable: true
                    ),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LogisticsProgressStatuses", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "LogisticTypes",
                schema: "Gateway",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: true
                    ),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LogisticTypes", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "MeetingAttendees",
                schema: "Gateway",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SeatNumber = table.Column<int>(type: "int", nullable: false),
                    MeetingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PositionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeetingAttendees", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "MeetingHosts",
                schema: "Gateway",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganisationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MeetingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeetingHosts", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "PersonProjects",
                schema: "Gateway",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonProjects", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                schema: "Gateway",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "Gateway",
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                schema: "Gateway",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "Gateway",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                schema: "Gateway",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: true
                    ),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_AspNetUserLogins",
                        x => new { x.LoginProvider, x.ProviderKey }
                    );
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "Gateway",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                schema: "Gateway",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "Gateway",
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "Gateway",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                schema: "Gateway",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_AspNetUserTokens",
                        x => new
                        {
                            x.UserId,
                            x.LoginProvider,
                            x.Name,
                        }
                    );
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "Gateway",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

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

            migrationBuilder.CreateTable(
                name: "Logistics",
                schema: "Gateway",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Price = table.Column<decimal>(
                        type: "decimal(18,2)",
                        precision: 18,
                        scale: 2,
                        nullable: false
                    ),
                    Description = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
                        nullable: true
                    ),
                    ExtraInfo = table.Column<string>(
                        type: "nvarchar(1000)",
                        maxLength: 1000,
                        nullable: true
                    ),
                    TypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ServiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SecurityLevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartLocationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EndLocationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProgressStatusId = table.Column<Guid>(
                        type: "uniqueidentifier",
                        nullable: false
                    ),
                    LogisticSecurityLevelId = table.Column<Guid>(
                        type: "uniqueidentifier",
                        nullable: true
                    ),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Logistics", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Logistics_Locations_EndLocationId",
                        column: x => x.EndLocationId,
                        principalSchema: "Gateway",
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_Logistics_Locations_StartLocationId",
                        column: x => x.StartLocationId,
                        principalSchema: "Gateway",
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_Logistics_LogisticSecurityLevels_LogisticSecurityLevelId",
                        column: x => x.LogisticSecurityLevelId,
                        principalSchema: "Gateway",
                        principalTable: "LogisticSecurityLevels",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_Logistics_LogisticTypes_TypeId",
                        column: x => x.TypeId,
                        principalSchema: "Gateway",
                        principalTable: "LogisticTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_Logistics_LogisticsProgressStatuses_ProgressStatusId",
                        column: x => x.ProgressStatusId,
                        principalSchema: "Gateway",
                        principalTable: "LogisticsProgressStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "LogisticMeetingAttendee",
                schema: "Gateway",
                columns: table => new
                {
                    AttendeesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LogisticsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_LogisticMeetingAttendee",
                        x => new { x.AttendeesId, x.LogisticsId }
                    );
                    table.ForeignKey(
                        name: "FK_LogisticMeetingAttendee_Logistics_LogisticsId",
                        column: x => x.LogisticsId,
                        principalSchema: "Gateway",
                        principalTable: "Logistics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_LogisticMeetingAttendee_MeetingAttendees_AttendeesId",
                        column: x => x.AttendeesId,
                        principalSchema: "Gateway",
                        principalTable: "MeetingAttendees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.InsertData(
                schema: "Gateway",
                table: "AspNetUsers",
                columns: columns,
                values: new object[]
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
                    "AQAAAAIAAYagAAAAEHMx2g0oTDHRObq9Y6UPTppCwzWrX6LzYGobHKOpd2M7lM2hFK0noSNDCyF343b5lw==",
                    null,
                    false,
                    "MQJ6FFIGKZG6HDXPLT2ZKZ7RY9AK1LMN",
                    false,
                    "admin",
                }
            );

            migrationBuilder.InsertData(
                schema: "Gateway",
                table: "ClassificationClearances",
                columns: columnsArray,
                values: new object[,]
                {
                    {
                        new Guid("91919191-9191-9191-9191-919191919101"),
                        new Guid("92929292-9292-9292-9292-929292929201"),
                        new Guid("33333333-3333-3333-3333-333333333001"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(404),
                        null,
                        null,
                    },
                    {
                        new Guid("91919191-9191-9191-9191-919191919102"),
                        new Guid("92929292-9292-9292-9292-929292929202"),
                        new Guid("33333333-3333-3333-3333-333333333002"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(407),
                        null,
                        null,
                    },
                    {
                        new Guid("91919191-9191-9191-9191-919191919103"),
                        new Guid("92929292-9292-9292-9292-929292929203"),
                        new Guid("33333333-3333-3333-3333-333333333003"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(409),
                        null,
                        null,
                    },
                    {
                        new Guid("91919191-9191-9191-9191-919191919104"),
                        new Guid("92929292-9292-9292-9292-929292929204"),
                        new Guid("33333333-3333-3333-3333-333333333004"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(411),
                        null,
                        null,
                    },
                    {
                        new Guid("91919191-9191-9191-9191-919191919105"),
                        new Guid("92929292-9292-9292-9292-929292929205"),
                        new Guid("33333333-3333-3333-3333-333333333005"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(414),
                        null,
                        null,
                    },
                    {
                        new Guid("91919191-9191-9191-9191-919191919106"),
                        new Guid("92929292-9292-9292-9292-929292929206"),
                        new Guid("33333333-3333-3333-3333-333333333006"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(416),
                        null,
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Gateway",
                table: "Encounters",
                columns: columnsArray0,
                values: new object[,]
                {
                    {
                        new Guid("12121212-1212-1212-1212-121212121201"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(420),
                        null,
                        new Guid("ffffffff-9999-9999-9999-999999999001"),
                        new Guid("13131313-1313-1313-1313-131313131301"),
                        null,
                    },
                    {
                        new Guid("12121212-1212-1212-1212-121212121202"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(422),
                        null,
                        new Guid("ffffffff-9999-9999-9999-999999999002"),
                        new Guid("13131313-1313-1313-1313-131313131302"),
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Gateway",
                table: "Locations",
                columns: columnsArray1,
                values: new object[,]
                {
                    {
                        new Guid("10101010-1010-1010-1010-101010101001"),
                        "Brussels",
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(321),
                        null,
                        50.850299999999997,
                        4.3517000000000001,
                        "Radisson Collection Grand Place Brussels",
                        "47",
                        "1000",
                        "Wolvengrracht",
                        null,
                    },
                    {
                        new Guid("10101010-1010-1010-1010-101010101002"),
                        "Brussels",
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(329),
                        null,
                        50.850299999999997,
                        4.3517000000000001,
                        "Hotel Le Plaza Brussels",
                        "118",
                        "1000",
                        "Adolphe Maxlaan",
                        null,
                    },
                    {
                        new Guid("10101010-1010-1010-1010-101010101003"),
                        "Roeselare",
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(332),
                        null,
                        50.865499999999997,
                        3.1305999999999998,
                        "Boury Roeselare",
                        "300",
                        "8800",
                        "Rumbeeksesteenweg",
                        null,
                    },
                    {
                        new Guid("10101010-1010-1010-1010-101010101004"),
                        "Zaventem",
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(334),
                        null,
                        50.901400000000002,
                        4.4843000000000002,
                        "Brussels Airport",
                        "1",
                        "1930",
                        "Avenue de l'Aéroport",
                        null,
                    },
                    {
                        new Guid("10101010-1010-1010-1010-101010101005"),
                        "Brussels",
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(338),
                        null,
                        50.8949,
                        4.3403999999999998,
                        "Atomium",
                        "1",
                        "1020",
                        "Atomiumplein",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                columns: columnsArray2,
                values: new object[,]
                {
                    {
                        new Guid("40404040-4040-4040-4040-404040404001"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(362),
                        null,
                        "Standaard logistiek zonder speciale beveiligingsmaatregelen",
                        "Geen beveiliging",
                        null,
                    },
                    {
                        new Guid("40404040-4040-4040-4040-404040404002"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(364),
                        null,
                        "Algemene veiligheidscontroles en standaard protocollen",
                        "Basis beveiliging",
                        null,
                    },
                    {
                        new Guid("40404040-4040-4040-4040-404040404003"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(365),
                        null,
                        "Politiebegeleiding tijdens transport",
                        "Politie escorte",
                        null,
                    },
                    {
                        new Guid("40404040-4040-4040-4040-404040404004"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(367),
                        null,
                        "Militaire escort en beveiligingspersoneel",
                        "Militaire beveiliging",
                        null,
                    },
                    {
                        new Guid("40404040-4040-4040-4040-404040404005"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(368),
                        null,
                        "Inzet van speciale beveiligingseenheden voor hoogrisico transport",
                        "Speciale eenheden",
                        null,
                    },
                    {
                        new Guid("40404040-4040-4040-4040-404040404006"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(370),
                        null,
                        "Onopvallend transport met vermomde voertuigen en personeel",
                        "Covert transport",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Gateway",
                table: "LogisticTypes",
                columns: columnsArray3,
                values: new object[,]
                {
                    {
                        new Guid("20202020-2020-2020-2020-202020202001"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(341),
                        null,
                        "Transport",
                        null,
                    },
                    {
                        new Guid("20202020-2020-2020-2020-202020202002"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(342),
                        null,
                        "Accommodatie",
                        null,
                    },
                    {
                        new Guid("20202020-2020-2020-2020-202020202003"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(344),
                        null,
                        "Catering",
                        null,
                    },
                    {
                        new Guid("20202020-2020-2020-2020-202020202004"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(345),
                        null,
                        "Beveiliging",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                columns: columnsArray2,
                values: new object[,]
                {
                    {
                        new Guid("30303030-3030-3030-3030-303030303001"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(350),
                        null,
                        "Logistiek moet nog gepland worden",
                        "Te plannen",
                        null,
                    },
                    {
                        new Guid("30303030-3030-3030-3030-303030303002"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(351),
                        null,
                        "Logistiek is gepland",
                        "Gepland",
                        null,
                    },
                    {
                        new Guid("30303030-3030-3030-3030-303030303003"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(352),
                        null,
                        "Logistiek wordt voorbereid",
                        "In voorbereiding",
                        null,
                    },
                    {
                        new Guid("30303030-3030-3030-3030-303030303004"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(355),
                        null,
                        "Logistiek is klaar voor uitvoering",
                        "Klaar",
                        null,
                    },
                    {
                        new Guid("30303030-3030-3030-3030-303030303005"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(356),
                        null,
                        "Logistiek is momenteel actief",
                        "Lopend",
                        null,
                    },
                    {
                        new Guid("30303030-3030-3030-3030-303030303006"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(358),
                        null,
                        "Logistiek is afgerond",
                        "Voltooid",
                        null,
                    },
                    {
                        new Guid("30303030-3030-3030-3030-303030303007"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(359),
                        null,
                        "Logistiek is geannuleerd",
                        "Geannuleerd",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Gateway",
                table: "MeetingAttendees",
                columns: columnsArray4,
                values: new object[,]
                {
                    {
                        new Guid("50505050-5050-5050-5050-505050505001"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(377),
                        null,
                        new Guid("ffffffff-9999-9999-9999-999999999001"),
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                        new Guid("88888888-8888-8888-8888-888888888001"),
                        1,
                        null,
                    },
                    {
                        new Guid("50505050-5050-5050-5050-505050505002"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(380),
                        null,
                        new Guid("ffffffff-9999-9999-9999-999999999001"),
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                        new Guid("88888888-8888-8888-8888-888888888002"),
                        2,
                        null,
                    },
                    {
                        new Guid("50505050-5050-5050-5050-505050505003"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(383),
                        null,
                        new Guid("ffffffff-9999-9999-9999-999999999002"),
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc03"),
                        new Guid("88888888-8888-8888-8888-888888888003"),
                        3,
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Gateway",
                table: "MeetingHosts",
                columns: columnsArray5,
                values: new object[,]
                {
                    {
                        new Guid("70707070-7070-7070-7070-707070707001"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(389),
                        null,
                        new Guid("ffffffff-9999-9999-9999-999999999001"),
                        new Guid("99999999-9999-9999-9999-999999999001"),
                        null,
                    },
                    {
                        new Guid("70707070-7070-7070-7070-707070707002"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(391),
                        null,
                        new Guid("ffffffff-9999-9999-9999-999999999002"),
                        new Guid("99999999-9999-9999-9999-999999999004"),
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Gateway",
                table: "PersonProjects",
                columns: columnsArray6,
                values: new object[,]
                {
                    {
                        new Guid("80808080-8080-8080-8080-808080808001"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(395),
                        null,
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                        new Guid("dddddddd-7777-7777-7777-777777777001"),
                        null,
                    },
                    {
                        new Guid("80808080-8080-8080-8080-808080808002"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(398),
                        null,
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                        new Guid("dddddddd-7777-7777-7777-777777777001"),
                        null,
                    },
                    {
                        new Guid("80808080-8080-8080-8080-808080808003"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(400),
                        null,
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc03"),
                        new Guid("dddddddd-7777-7777-7777-777777777002"),
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Gateway",
                table: "Logistics",
                columns: columnsArray7,
                values: new object[,]
                {
                    {
                        new Guid("14141414-1414-1414-1414-141414141401"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(497),
                        null,
                        "VIP transport met beveiliging",
                        new DateTime(2026, 1, 20, 21, 32, 58, 1, DateTimeKind.Local).AddTicks(489),
                        new Guid("10101010-1010-1010-1010-101010101003"),
                        "Vereist politie escorte en beveiligde voertuig. Contacteer 24u voor vertrek.",
                        null,
                        250.00m,
                        new Guid("30303030-3030-3030-3030-303030303002"),
                        new Guid("40404040-4040-4040-4040-404040404003"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa003"),
                        new DateTime(2026, 1, 19, 21, 32, 58, 1, DateTimeKind.Local).AddTicks(432),
                        new Guid("10101010-1010-1010-1010-101010101001"),
                        new Guid("20202020-2020-2020-2020-202020202001"),
                        null,
                    },
                    {
                        new Guid("14141414-1414-1414-1414-141414141402"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(506),
                        null,
                        "Executive suite met ontbijt en beveiliging",
                        new DateTime(2026, 1, 23, 21, 32, 58, 1, DateTimeKind.Local).AddTicks(500),
                        new Guid("10101010-1010-1010-1010-101010101002"),
                        "Speciale eenheden beveiliging 24/7. Suite op top verdiep met panoramisch uitzicht.",
                        null,
                        1200.00m,
                        new Guid("30303030-3030-3030-3030-303030303001"),
                        new Guid("40404040-4040-4040-4040-404040404005"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                        new DateTime(2026, 1, 21, 21, 32, 58, 1, DateTimeKind.Local).AddTicks(498),
                        new Guid("10101010-1010-1010-1010-101010101002"),
                        new Guid("20202020-2020-2020-2020-202020202002"),
                        null,
                    },
                    {
                        new Guid("14141414-1414-1414-1414-141414141403"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(666),
                        null,
                        "Lunch meeting voor 4 personen in exclusief restaurant",
                        new DateTime(2026, 1, 20, 21, 32, 58, 1, DateTimeKind.Local).AddTicks(659),
                        new Guid("10101010-1010-1010-1010-101010101003"),
                        "Menu al geselecteerd. Dieetwensen: 1 vegetarisch, 1 glutenvrij. Reservering onder naam 'Project Unicorn'.",
                        null,
                        350.00m,
                        new Guid("30303030-3030-3030-3030-303030303004"),
                        new Guid("40404040-4040-4040-4040-404040404002"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa004"),
                        new DateTime(2026, 1, 20, 21, 32, 58, 1, DateTimeKind.Local).AddTicks(657),
                        new Guid("10101010-1010-1010-1010-101010101003"),
                        new Guid("20202020-2020-2020-2020-202020202003"),
                        null,
                    },
                    {
                        new Guid("14141414-1414-1414-1414-141414141404"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(676),
                        null,
                        "Pickup van Brussels Airport met beveiligde transport",
                        new DateTime(2026, 1, 22, 21, 32, 58, 1, DateTimeKind.Local).AddTicks(670),
                        new Guid("10101010-1010-1010-1010-101010101001"),
                        "Vlucht BA847 om 14:30. Chauffeur wacht bij aankomsthal met naambord. Bagage limiet: 2 koffers per persoon.",
                        null,
                        180.00m,
                        new Guid("30303030-3030-3030-3030-303030303002"),
                        new Guid("40404040-4040-4040-4040-404040404003"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa003"),
                        new DateTime(2026, 1, 22, 21, 32, 58, 1, DateTimeKind.Local).AddTicks(668),
                        new Guid("10101010-1010-1010-1010-101010101004"),
                        new Guid("20202020-2020-2020-2020-202020202001"),
                        null,
                    },
                    {
                        new Guid("14141414-1414-1414-1414-141414141405"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(685),
                        null,
                        "tour door Brussel met professionele gids",
                        new DateTime(2026, 1, 23, 21, 32, 58, 1, DateTimeKind.Local).AddTicks(680),
                        new Guid("10101010-1010-1010-1010-101010101001"),
                        "Gids spreekt Engels en Nederlands. Tour duurt 3 uur. Focus op historische centrum en EU instellingen.",
                        null,
                        450.00m,
                        new Guid("30303030-3030-3030-3030-303030303004"),
                        new Guid("40404040-4040-4040-4040-404040404002"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                        new DateTime(2026, 1, 23, 21, 32, 58, 1, DateTimeKind.Local).AddTicks(678),
                        new Guid("10101010-1010-1010-1010-101010101001"),
                        new Guid("20202020-2020-2020-2020-202020202004"),
                        null,
                    },
                    {
                        new Guid("14141414-1414-1414-1414-141414141406"),
                        new DateTime(2026, 1, 18, 20, 32, 58, 1, DateTimeKind.Utc).AddTicks(694),
                        null,
                        "Bezoek aan Atomium met skip-the-line tickets",
                        new DateTime(2026, 1, 24, 21, 32, 58, 1, DateTimeKind.Local).AddTicks(688),
                        new Guid("10101010-1010-1010-1010-101010101005"),
                        "Tickets reeds aangekocht. Ontmoetingspunt: ingang Atomium om 10:00. Duur bezoek: 2 uur.",
                        null,
                        85.00m,
                        new Guid("30303030-3030-3030-3030-303030303004"),
                        new Guid("40404040-4040-4040-4040-404040404001"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa004"),
                        new DateTime(2026, 1, 24, 21, 32, 58, 1, DateTimeKind.Local).AddTicks(686),
                        new Guid("10101010-1010-1010-1010-101010101001"),
                        new Guid("20202020-2020-2020-2020-202020202003"),
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Gateway",
                table: "LogisticMeetingAttendee",
                columns: columnsArray8,
                values: new object[,]
                {
                    {
                        new Guid("50505050-5050-5050-5050-505050505001"),
                        new Guid("14141414-1414-1414-1414-141414141401"),
                    },
                    {
                        new Guid("50505050-5050-5050-5050-505050505001"),
                        new Guid("14141414-1414-1414-1414-141414141404"),
                    },
                    {
                        new Guid("50505050-5050-5050-5050-505050505002"),
                        new Guid("14141414-1414-1414-1414-141414141402"),
                    },
                    {
                        new Guid("50505050-5050-5050-5050-505050505002"),
                        new Guid("14141414-1414-1414-1414-141414141405"),
                    },
                    {
                        new Guid("50505050-5050-5050-5050-505050505003"),
                        new Guid("14141414-1414-1414-1414-141414141403"),
                    },
                    {
                        new Guid("50505050-5050-5050-5050-505050505003"),
                        new Guid("14141414-1414-1414-1414-141414141406"),
                    },
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                schema: "Gateway",
                table: "AspNetRoleClaims",
                column: "RoleId"
            );

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                schema: "Gateway",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                schema: "Gateway",
                table: "AspNetUserClaims",
                column: "UserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                schema: "Gateway",
                table: "AspNetUserLogins",
                column: "UserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                schema: "Gateway",
                table: "AspNetUserRoles",
                column: "RoleId"
            );

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                schema: "Gateway",
                table: "AspNetUsers",
                column: "NormalizedEmail"
            );

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                schema: "Gateway",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL"
            );

            migrationBuilder.CreateIndex(
                name: "IX_LocationMeetings_LocationId",
                schema: "Gateway",
                table: "LocationMeetings",
                column: "LocationId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_LogisticMeetingAttendee_LogisticsId",
                schema: "Gateway",
                table: "LogisticMeetingAttendee",
                column: "LogisticsId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Logistics_EndLocationId",
                schema: "Gateway",
                table: "Logistics",
                column: "EndLocationId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Logistics_LogisticSecurityLevelId",
                schema: "Gateway",
                table: "Logistics",
                column: "LogisticSecurityLevelId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Logistics_ProgressStatusId",
                schema: "Gateway",
                table: "Logistics",
                column: "ProgressStatusId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Logistics_StartLocationId",
                schema: "Gateway",
                table: "Logistics",
                column: "StartLocationId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Logistics_TypeId",
                schema: "Gateway",
                table: "Logistics",
                column: "TypeId"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "AspNetRoleClaims", schema: "Gateway");

            migrationBuilder.DropTable(name: "AspNetUserClaims", schema: "Gateway");

            migrationBuilder.DropTable(name: "AspNetUserLogins", schema: "Gateway");

            migrationBuilder.DropTable(name: "AspNetUserRoles", schema: "Gateway");

            migrationBuilder.DropTable(name: "AspNetUserTokens", schema: "Gateway");

            migrationBuilder.DropTable(name: "ClassificationClearances", schema: "Gateway");

            migrationBuilder.DropTable(name: "Encounters", schema: "Gateway");

            migrationBuilder.DropTable(name: "LocationMeetings", schema: "Gateway");

            migrationBuilder.DropTable(name: "LogisticMeetingAttendee", schema: "Gateway");

            migrationBuilder.DropTable(name: "MeetingHosts", schema: "Gateway");

            migrationBuilder.DropTable(name: "PersonProjects", schema: "Gateway");

            migrationBuilder.DropTable(name: "AspNetRoles", schema: "Gateway");

            migrationBuilder.DropTable(name: "AspNetUsers", schema: "Gateway");

            migrationBuilder.DropTable(name: "Logistics", schema: "Gateway");

            migrationBuilder.DropTable(name: "MeetingAttendees", schema: "Gateway");

            migrationBuilder.DropTable(name: "Locations", schema: "Gateway");

            migrationBuilder.DropTable(name: "LogisticSecurityLevels", schema: "Gateway");

            migrationBuilder.DropTable(name: "LogisticTypes", schema: "Gateway");

            migrationBuilder.DropTable(name: "LogisticsProgressStatuses", schema: "Gateway");
        }
    }
}
