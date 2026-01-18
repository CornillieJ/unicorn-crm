using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Wx1.Unicorn.Api.Crm.Core.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        private static readonly string[] columns = new[] { "Id", "CreatedAt", "DeletedAt", "Name", "UpdatedAt" };
        private static readonly string[] columnsArray = new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" };
        private static readonly string[] columnsArray0 = new[]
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
        private static readonly string[] columnsArray1 = new[]
                {
                    "Id",
                    "Abbreviation",
                    "CreatedAt",
                    "DeletedAt",
                    "Name",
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
        private static readonly string[] columnsArray3 = new[]
                {
                    "Id",
                    "CreatedAt",
                    "DeletedAt",
                    "Description",
                    "Name",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray4 = new[] { "Id", "CreatedAt", "DeletedAt", "Plate", "UpdatedAt" };
        private static readonly string[] columnsArray5 = new[] { "Id", "CreatedAt", "DeletedAt", "Title", "UpdatedAt" };
        private static readonly string[] columnsArray6 = new[] { "RoleId", "UserId" };
        private static readonly string[] columnsArray7 = new[]
                {
                    "Id",
                    "CountryId",
                    "CreatedAt",
                    "DeletedAt",
                    "Description",
                    "Name",
                    "TypeId",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray8 = new[]
                {
                    "Id",
                    "City",
                    "CountryId",
                    "CreatedAt",
                    "DeletedAt",
                    "Name",
                    "Number",
                    "PostalCode",
                    "Street",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray9 = new[] { "AmenitiesId", "ServicesId" };
        private static readonly string[] columnsArray10 = new[]
                {
                    "Id",
                    "City",
                    "CreatedAt",
                    "DeletedAt",
                    "Description",
                    "Name",
                    "Number",
                    "OrganisationId",
                    "PostalCode",
                    "Street",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray11 = new[] { "DepartmentsId", "LicensePlatesId" };
        private static readonly string[] columnsArray12 = new[]
                {
                    "Id",
                    "City",
                    "ClearanceLevelId",
                    "CountryId",
                    "CreatedAt",
                    "DeletedAt",
                    "DepartmentId",
                    "Email",
                    "FirstName",
                    "LastName",
                    "Mobile",
                    "Number",
                    "Phone",
                    "PostalCode",
                    "Street",
                    "UpdatedAt",
                    "Website",
                };
        private static readonly string[] columnsArray13 = new[]
                {
                    "Id",
                    "CreatedAt",
                    "DeletedAt",
                    "DepartmentId",
                    "EmailAddress",
                    "Mobile",
                    "Name",
                    "PersonId",
                    "Phone",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray14 = new[]
                {
                    "Id",
                    "ContentType",
                    "CreatedAt",
                    "DeletedAt",
                    "Description",
                    "DocumentUrl",
                    "Name",
                    "PersonId",
                    "TypeId",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray15 = new[]
                {
                    "Id",
                    "CreatedAt",
                    "DeletedAt",
                    "Description",
                    "EndDate",
                    "HistoryTypeId",
                    "PersonId",
                    "StartDate",
                    "Title",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray16 = new[]
                {
                    "Id",
                    "Content",
                    "CreatedAt",
                    "DeletedAt",
                    "PersonId",
                    "TypeId",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray17 = new[] { "LicensePlatesId", "PeopleId" };
        private static readonly string[] columnsArray18 = new[] { "PeopleId", "PositionsId" };
        private static readonly string[] columnsArray19 = new[]
                {
                    "Id",
                    "CreatedAt",
                    "DeletedAt",
                    "Person1Id",
                    "Person2Id",
                    "PersonId",
                    "UpdatedAt",
                };

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(name: "CRM");

            migrationBuilder.CreateTable(
                name: "Amenities",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Amenities", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                schema: "CRM",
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
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Email = table.Column<string>(
                        type: "nvarchar(256)",
                        maxLength: 256,
                        nullable: false
                    ),
                    UserName = table.Column<string>(
                        type: "nvarchar(256)",
                        maxLength: 256,
                        nullable: false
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
                name: "ClearanceLevels",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClearanceLevels", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "Countries",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                    Abbreviation = table.Column<string>(
                        type: "nvarchar(3)",
                        maxLength: 3,
                        nullable: false
                    ),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "DocumentTypes",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                    Description = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
                        nullable: true
                    ),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentTypes", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "HistoryTypes",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                    Description = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
                        nullable: true
                    ),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistoryTypes", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "InsightTypes",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                    Description = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
                        nullable: true
                    ),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InsightTypes", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "LicensePlates",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Plate = table.Column<string>(
                        type: "nvarchar(20)",
                        maxLength: 20,
                        nullable: false
                    ),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LicensePlates", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "OrganisationTypes",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                    Description = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
                        nullable: true
                    ),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganisationTypes", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "Positions",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Positions", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                schema: "CRM",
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
                        principalSchema: "CRM",
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                schema: "CRM",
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
                        principalSchema: "CRM",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                schema: "CRM",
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
                        principalSchema: "CRM",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                schema: "CRM",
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
                        principalSchema: "CRM",
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "CRM",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                schema: "CRM",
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
                        principalSchema: "CRM",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Services",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(200)",
                        maxLength: 200,
                        nullable: false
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
                    PostalCode = table.Column<string>(
                        type: "nvarchar(20)",
                        maxLength: 20,
                        nullable: true
                    ),
                    City = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: true
                    ),
                    CountryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Services_Countries_CountryId",
                        column: x => x.CountryId,
                        principalSchema: "CRM",
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Organisations",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(200)",
                        maxLength: 200,
                        nullable: false
                    ),
                    Description = table.Column<string>(
                        type: "nvarchar(1000)",
                        maxLength: 1000,
                        nullable: true
                    ),
                    TypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CountryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Organisations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Organisations_Countries_CountryId",
                        column: x => x.CountryId,
                        principalSchema: "CRM",
                        principalTable: "Countries",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_Organisations_OrganisationTypes_TypeId",
                        column: x => x.TypeId,
                        principalSchema: "CRM",
                        principalTable: "OrganisationTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AmenityService",
                schema: "CRM",
                columns: table => new
                {
                    AmenitiesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ServicesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AmenityService", x => new { x.AmenitiesId, x.ServicesId });
                    table.ForeignKey(
                        name: "FK_AmenityService_Amenities_AmenitiesId",
                        column: x => x.AmenitiesId,
                        principalSchema: "CRM",
                        principalTable: "Amenities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_AmenityService_Services_ServicesId",
                        column: x => x.ServicesId,
                        principalSchema: "CRM",
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Departments",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                    Description = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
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
                    PostalCode = table.Column<string>(
                        type: "nvarchar(20)",
                        maxLength: 20,
                        nullable: true
                    ),
                    City = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: true
                    ),
                    OrganisationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Departments_Organisations_OrganisationId",
                        column: x => x.OrganisationId,
                        principalSchema: "CRM",
                        principalTable: "Organisations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "DepartmentLicensePlate",
                schema: "CRM",
                columns: table => new
                {
                    DepartmentsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LicensePlatesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_DepartmentLicensePlate",
                        x => new { x.DepartmentsId, x.LicensePlatesId }
                    );
                    table.ForeignKey(
                        name: "FK_DepartmentLicensePlate_Departments_DepartmentsId",
                        column: x => x.DepartmentsId,
                        principalSchema: "CRM",
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_DepartmentLicensePlate_LicensePlates_LicensePlatesId",
                        column: x => x.LicensePlatesId,
                        principalSchema: "CRM",
                        principalTable: "LicensePlates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "People",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                    LastName = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                    Email = table.Column<string>(
                        type: "nvarchar(200)",
                        maxLength: 200,
                        nullable: true
                    ),
                    Phone = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: true
                    ),
                    Mobile = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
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
                    PostalCode = table.Column<string>(
                        type: "nvarchar(20)",
                        maxLength: 20,
                        nullable: true
                    ),
                    City = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: true
                    ),
                    Website = table.Column<string>(
                        type: "nvarchar(200)",
                        maxLength: 200,
                        nullable: true
                    ),
                    DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CountryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ClearanceLevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_People", x => x.Id);
                    table.ForeignKey(
                        name: "FK_People_ClearanceLevels_ClearanceLevelId",
                        column: x => x.ClearanceLevelId,
                        principalSchema: "CRM",
                        principalTable: "ClearanceLevels",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_People_Countries_CountryId",
                        column: x => x.CountryId,
                        principalSchema: "CRM",
                        principalTable: "Countries",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_People_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "CRM",
                        principalTable: "Departments",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Documents",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: true
                    ),
                    DocumentUrl = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
                        nullable: false
                    ),
                    ContentType = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: true
                    ),
                    Description = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
                        nullable: true
                    ),
                    PersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Documents_DocumentTypes_TypeId",
                        column: x => x.TypeId,
                        principalSchema: "CRM",
                        principalTable: "DocumentTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_Documents_People_PersonId",
                        column: x => x.PersonId,
                        principalSchema: "CRM",
                        principalTable: "People",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Histories",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(
                        type: "nvarchar(200)",
                        maxLength: 200,
                        nullable: false
                    ),
                    Description = table.Column<string>(
                        type: "nvarchar(1000)",
                        maxLength: 1000,
                        nullable: true
                    ),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HistoryTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Histories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Histories_HistoryTypes_HistoryTypeId",
                        column: x => x.HistoryTypeId,
                        principalSchema: "CRM",
                        principalTable: "HistoryTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_Histories_People_PersonId",
                        column: x => x.PersonId,
                        principalSchema: "CRM",
                        principalTable: "People",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Insights",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Content = table.Column<string>(
                        type: "nvarchar(2000)",
                        maxLength: 2000,
                        nullable: false
                    ),
                    PersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Insights", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Insights_InsightTypes_TypeId",
                        column: x => x.TypeId,
                        principalSchema: "CRM",
                        principalTable: "InsightTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_Insights_People_PersonId",
                        column: x => x.PersonId,
                        principalSchema: "CRM",
                        principalTable: "People",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "LicensePlatePerson",
                schema: "CRM",
                columns: table => new
                {
                    LicensePlatesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PeopleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_LicensePlatePerson",
                        x => new { x.LicensePlatesId, x.PeopleId }
                    );
                    table.ForeignKey(
                        name: "FK_LicensePlatePerson_LicensePlates_LicensePlatesId",
                        column: x => x.LicensePlatesId,
                        principalSchema: "CRM",
                        principalTable: "LicensePlates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_LicensePlatePerson_People_PeopleId",
                        column: x => x.PeopleId,
                        principalSchema: "CRM",
                        principalTable: "People",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "PersonPosition",
                schema: "CRM",
                columns: table => new
                {
                    PeopleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PositionsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonPosition", x => new { x.PeopleId, x.PositionsId });
                    table.ForeignKey(
                        name: "FK_PersonPosition_People_PeopleId",
                        column: x => x.PeopleId,
                        principalSchema: "CRM",
                        principalTable: "People",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_PersonPosition_Positions_PositionsId",
                        column: x => x.PositionsId,
                        principalSchema: "CRM",
                        principalTable: "Positions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "PointsOfContact",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(200)",
                        maxLength: 200,
                        nullable: true
                    ),
                    EmailAddress = table.Column<string>(
                        type: "nvarchar(200)",
                        maxLength: 200,
                        nullable: true
                    ),
                    Phone = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: true
                    ),
                    Mobile = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: true
                    ),
                    DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PointsOfContact", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PointsOfContact_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "CRM",
                        principalTable: "Departments",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_PointsOfContact_People_PersonId",
                        column: x => x.PersonId,
                        principalSchema: "CRM",
                        principalTable: "People",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Relations",
                schema: "CRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Person1Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Person2Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Relations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Relations_People_Person1Id",
                        column: x => x.Person1Id,
                        principalSchema: "CRM",
                        principalTable: "People",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_Relations_People_Person2Id",
                        column: x => x.Person2Id,
                        principalSchema: "CRM",
                        principalTable: "People",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_Relations_People_PersonId",
                        column: x => x.PersonId,
                        principalSchema: "CRM",
                        principalTable: "People",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "Amenities",
                columns: columns,
                values: new object[,]
                {
                    {
                        new Guid("77777777-7777-7777-7777-777777777001"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8895),
                        null,
                        "Wi-Fi",
                        null,
                    },
                    {
                        new Guid("77777777-7777-7777-7777-777777777002"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8896),
                        null,
                        "Parking",
                        null,
                    },
                    {
                        new Guid("77777777-7777-7777-7777-777777777003"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1695),
                        null,
                        "Ontbijt",
                        null,
                    },
                    {
                        new Guid("77777777-7777-7777-7777-777777777004"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1706),
                        null,
                        "Restaurant",
                        null,
                    },
                    {
                        new Guid("77777777-7777-7777-7777-777777777005"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1710),
                        null,
                        "Gym",
                        null,
                    },
                    {
                        new Guid("77777777-7777-7777-7777-777777777006"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1713),
                        null,
                        "Bar",
                        null,
                    },
                    {
                        new Guid("77777777-7777-7777-7777-777777777008"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1717),
                        null,
                        "Airco",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "AspNetRoles",
                columns: columnsArray,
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
                columns: columnsArray0,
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
                        "AQAAAAIAAYagAAAAELricjP6CNOfXPAjkRQ3FNRBDMzxcgzrMDKIF2VF9YmLJvpiFtbnAeGfCi4omqmJbA==",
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
                        "AQAAAAIAAYagAAAAEDNDVythMJhzkZ33dMOs7+s3I5tQPNgS7Sv306ht7Pby5CZqPsKqMTzzIo5I8VXCTA==",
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
                table: "ClearanceLevels",
                columns: columns,
                values: new object[,]
                {
                    {
                        new Guid("33333333-3333-3333-3333-333333333001"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8856),
                        null,
                        "Publiek",
                        null,
                    },
                    {
                        new Guid("33333333-3333-3333-3333-333333333002"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8857),
                        null,
                        "Gevoelig - niet geclassificeerd",
                        null,
                    },
                    {
                        new Guid("33333333-3333-3333-3333-333333333003"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8859),
                        null,
                        "Vertrouwelijk",
                        null,
                    },
                    {
                        new Guid("33333333-3333-3333-3333-333333333004"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8860),
                        null,
                        "Geheim",
                        null,
                    },
                    {
                        new Guid("33333333-3333-3333-3333-333333333005"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8862),
                        null,
                        "Zeer geheim",
                        null,
                    },
                    {
                        new Guid("33333333-3333-3333-3333-333333333006"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8863),
                        null,
                        "Zeer geheim - Codewoord",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "Countries",
                columns: columnsArray1,
                values: new object[,]
                {
                    {
                        new Guid("11111111-1111-1111-1111-111111111001"),
                        "BE",
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8830),
                        null,
                        "België",
                        null,
                    },
                    {
                        new Guid("11111111-1111-1111-1111-111111111002"),
                        "NL",
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8836),
                        null,
                        "Nederland",
                        null,
                    },
                    {
                        new Guid("11111111-1111-1111-1111-111111111003"),
                        "VK",
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8838),
                        null,
                        "Verenigd Koninkrijk",
                        null,
                    },
                    {
                        new Guid("11111111-1111-1111-1111-111111111004"),
                        "FR",
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8840),
                        null,
                        "Frankrijk",
                        null,
                    },
                    {
                        new Guid("11111111-1111-1111-1111-111111111005"),
                        "CA",
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8843),
                        null,
                        "Canada",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "DocumentTypes",
                columns: columnsArray2,
                values: new object[,]
                {
                    {
                        new Guid("44444444-4444-4444-4444-444444444001"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8868),
                        null,
                        "Passport",
                        "Passport",
                        null,
                    },
                    {
                        new Guid("44444444-4444-4444-4444-444444444002"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8869),
                        null,
                        "Identiteitskaart",
                        "Identiteitskaart",
                        null,
                    },
                    {
                        new Guid("44444444-4444-4444-4444-444444444003"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8870),
                        null,
                        "Rijbewijs",
                        "Rijbewijs",
                        null,
                    },
                    {
                        new Guid("44444444-4444-4444-4444-444444444004"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8872),
                        null,
                        "Bewijs van veiligheidsmachtiging",
                        "Certificaat van veiligheidsmachtiging",
                        null,
                    },
                    {
                        new Guid("44444444-4444-4444-4444-444444444005"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8873),
                        null,
                        "Contract",
                        "Werknemers contract",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "HistoryTypes",
                columns: columnsArray2,
                values: new object[,]
                {
                    {
                        new Guid("55555555-5555-5555-5555-555555555001"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8877),
                        null,
                        "overzicht van vorige werkervaringen",
                        "Cirriculum vitae",
                        null,
                    },
                    {
                        new Guid("55555555-5555-5555-5555-555555555002"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8878),
                        null,
                        "Diploma van de gevolgde opleiding",
                        "Diploma",
                        null,
                    },
                    {
                        new Guid("55555555-5555-5555-5555-555555555003"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8880),
                        null,
                        "Bewijs van de gevolgde training",
                        "Training",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "InsightTypes",
                columns: columnsArray3,
                values: new object[,]
                {
                    {
                        new Guid("66666666-6666-6666-6666-666666666001"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8886),
                        null,
                        "Algemene notitie",
                        "Notitie",
                        null,
                    },
                    {
                        new Guid("66666666-6666-6666-6666-666666666002"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8888),
                        null,
                        "Risico gerelateerde informatie",
                        "Risico",
                        null,
                    },
                    {
                        new Guid("66666666-6666-6666-6666-666666666003"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8889),
                        null,
                        "Voorkeuren",
                        "Voorkeur",
                        null,
                    },
                    {
                        new Guid("66666666-6666-6666-6666-666666666004"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8891),
                        null,
                        "Allergieën",
                        "Allergie",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "LicensePlates",
                columns: columnsArray4,
                values: new object[,]
                {
                    {
                        new Guid("12121212-1212-1212-1212-121212121201"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2398),
                        null,
                        "1-ABC-123",
                        null,
                    },
                    {
                        new Guid("12121212-1212-1212-1212-121212121202"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2402),
                        null,
                        "2-XYZ-789",
                        null,
                    },
                    {
                        new Guid("12121212-1212-1212-1212-121212121203"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2405),
                        null,
                        "2-HHA-413",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "OrganisationTypes",
                columns: columnsArray3,
                values: new object[,]
                {
                    {
                        new Guid("22222222-2222-2222-2222-222222222001"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8849),
                        null,
                        "Nationaal defensie/leger",
                        "Defensie",
                        null,
                    },
                    {
                        new Guid("22222222-2222-2222-2222-222222222002"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8850),
                        null,
                        "Inlichtingen- en veiligheidsdienst",
                        "Inlichtingendienst",
                        null,
                    },
                    {
                        new Guid("22222222-2222-2222-2222-222222222003"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8851),
                        null,
                        "Buitenlandse partnerorganisatie",
                        "Internationale partner",
                        null,
                    },
                    {
                        new Guid("22222222-2222-2222-2222-222222222004"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 303, DateTimeKind.Utc).AddTicks(8853),
                        null,
                        "Externe leverancier of contractant",
                        "Dienstverlener",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "Positions",
                columns: columnsArray5,
                values: new object[,]
                {
                    {
                        new Guid("88888888-8888-8888-8888-888888888001"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1726),
                        null,
                        "Analist",
                        null,
                    },
                    {
                        new Guid("88888888-8888-8888-8888-888888888002"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1730),
                        null,
                        "Voorzitter",
                        null,
                    },
                    {
                        new Guid("88888888-8888-8888-8888-888888888003"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1734),
                        null,
                        "Notulist",
                        null,
                    },
                    {
                        new Guid("88888888-8888-8888-8888-888888888004"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1738),
                        null,
                        "Deelnemer",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "AspNetUserRoles",
                columns: columnsArray6,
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

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "Organisations",
                columns: columnsArray7,
                values: new object[,]
                {
                    {
                        new Guid("99999999-9999-9999-9999-999999999001"),
                        new Guid("11111111-1111-1111-1111-111111111002"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1752),
                        null,
                        "Britse buitenlandse inlichtingendienst",
                        "MI6",
                        new Guid("22222222-2222-2222-2222-222222222002"),
                        null,
                    },
                    {
                        new Guid("99999999-9999-9999-9999-999999999002"),
                        new Guid("11111111-1111-1111-1111-111111111005"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1760),
                        null,
                        "Canadese signals intelligence en cyber-defensie",
                        "CSE",
                        new Guid("22222222-2222-2222-2222-222222222002"),
                        null,
                    },
                    {
                        new Guid("99999999-9999-9999-9999-999999999003"),
                        new Guid("11111111-1111-1111-1111-111111111004"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1768),
                        null,
                        "Franse binnenlandse veiligheidsdienst",
                        "DGSI",
                        new Guid("22222222-2222-2222-2222-222222222001"),
                        null,
                    },
                    {
                        new Guid("99999999-9999-9999-9999-999999999004"),
                        new Guid("11111111-1111-1111-1111-111111111002"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1776),
                        null,
                        "Nederlandse militaire inlichtingen- en veiligheidsdienst",
                        "MIVD",
                        new Guid("22222222-2222-2222-2222-222222222002"),
                        null,
                    },
                    {
                        new Guid("99999999-9999-9999-9999-999999999005"),
                        null,
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1781),
                        null,
                        "Internationaal liaisonkantoor voor coördinatie met NAVO-partners",
                        "NATO",
                        new Guid("22222222-2222-2222-2222-222222222003"),
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "Services",
                columns: columnsArray8,
                values: new object[,]
                {
                    {
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                        "Brussels",
                        new Guid("11111111-1111-1111-1111-111111111001"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1794),
                        null,
                        "Radisson Collection Grand Place Brussels",
                        "47",
                        "1000",
                        "Wolvengrracht",
                        null,
                    },
                    {
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                        "Brussels",
                        new Guid("11111111-1111-1111-1111-111111111001"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1801),
                        null,
                        "Hotel Le Plaza Brussels",
                        "118",
                        "1000",
                        "Adolphe Maxlaan",
                        null,
                    },
                    {
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa003"),
                        "Brussels",
                        new Guid("11111111-1111-1111-1111-111111111001"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1808),
                        null,
                        "Taxisverts",
                        "50",
                        "1000",
                        "Maliestraat",
                        null,
                    },
                    {
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa004"),
                        "Roeselare",
                        new Guid("11111111-1111-1111-1111-111111111001"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1841),
                        null,
                        "Boury",
                        "300",
                        "8800",
                        "Rumbeeksesteenweg",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "AmenityService",
                columns: columnsArray9,
                values: new object[,]
                {
                    {
                        new Guid("77777777-7777-7777-7777-777777777001"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                    },
                    {
                        new Guid("77777777-7777-7777-7777-777777777001"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                    },
                    {
                        new Guid("77777777-7777-7777-7777-777777777002"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                    },
                    {
                        new Guid("77777777-7777-7777-7777-777777777002"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                    },
                    {
                        new Guid("77777777-7777-7777-7777-777777777002"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa004"),
                    },
                    {
                        new Guid("77777777-7777-7777-7777-777777777003"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                    },
                    {
                        new Guid("77777777-7777-7777-7777-777777777003"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                    },
                    {
                        new Guid("77777777-7777-7777-7777-777777777004"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                    },
                    {
                        new Guid("77777777-7777-7777-7777-777777777004"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                    },
                    {
                        new Guid("77777777-7777-7777-7777-777777777005"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                    },
                    {
                        new Guid("77777777-7777-7777-7777-777777777005"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                    },
                    {
                        new Guid("77777777-7777-7777-7777-777777777006"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                    },
                    {
                        new Guid("77777777-7777-7777-7777-777777777006"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                    },
                    {
                        new Guid("77777777-7777-7777-7777-777777777008"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa004"),
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "Departments",
                columns: columnsArray10,
                values: new object[,]
                {
                    {
                        new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb001"),
                        "Den Haag",
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1856),
                        null,
                        "SIGINT en telecominterceptie",
                        "Signals Intelligence Unit",
                        "12",
                        new Guid("99999999-9999-9999-9999-999999999004"),
                        "2511",
                        "Rijnstraat",
                        null,
                    },
                    {
                        new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb002"),
                        "London",
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1866),
                        null,
                        "MI6 veldoperatiedbureau",
                        "London Station - Ops",
                        "85",
                        new Guid("99999999-9999-9999-9999-999999999001"),
                        "SW1V 2",
                        "Vauxhall Bridge Road",
                        null,
                    },
                    {
                        new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb003"),
                        "Ottawa",
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1874),
                        null,
                        "Computer bescherming",
                        "Cyber security",
                        "1625",
                        new Guid("99999999-9999-9999-9999-999999999002"),
                        "K1K 0A0",
                        "Vanier Parkway",
                        null,
                    },
                    {
                        new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb004"),
                        "Parijs",
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1881),
                        null,
                        "Anti terrorisme afdeling",
                        "Anti terrorisme",
                        "84",
                        new Guid("99999999-9999-9999-9999-999999999003"),
                        "75008",
                        "Rue de Villiers",
                        null,
                    },
                    {
                        new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb005"),
                        "Neuilly-sur-Seine",
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1888),
                        null,
                        "Afdeling voor innovatie, advies en wetenschappelijke oplossingen",
                        "Science and Technology Organization",
                        "25",
                        new Guid("99999999-9999-9999-9999-999999999005"),
                        "F92201",
                        "B.P.",
                        null,
                    },
                    {
                        new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb006"),
                        "Casteau",
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1895),
                        null,
                        "Planning en uitvoeringsbureau militaire operaties",
                        "Allied Command Operations",
                        "",
                        new Guid("99999999-9999-9999-9999-999999999005"),
                        "7010",
                        "Rue Grande",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "DepartmentLicensePlate",
                columns: columnsArray11,
                values: new object[,]
                {
                    {
                        new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb001"),
                        new Guid("12121212-1212-1212-1212-121212121202"),
                    },
                    {
                        new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb005"),
                        new Guid("12121212-1212-1212-1212-121212121201"),
                    },
                    {
                        new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb005"),
                        new Guid("12121212-1212-1212-1212-121212121203"),
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "People",
                columns: columnsArray12,
                values: new object[,]
                {
                    {
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                        "Ledeberg",
                        new Guid("33333333-3333-3333-3333-333333333002"),
                        new Guid("11111111-1111-1111-1111-111111111004"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1946),
                        null,
                        new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb005"),
                        "Niels.VANNIEUWENBORGH@student.howest.be",
                        "Niels",
                        "Vannieuwenborgh",
                        "+32 473 67 35 76",
                        "17",
                        null,
                        "9050",
                        "Edward Blaesstraat",
                        null,
                        "https://www.instagram.com/shifty_hq/",
                    },
                    {
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                        null,
                        new Guid("33333333-3333-3333-3333-333333333006"),
                        new Guid("11111111-1111-1111-1111-111111111003"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(1963),
                        null,
                        new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb002"),
                        "Jeffrey.CORNILLIE@student.howest.be",
                        "Jeffrey",
                        "Cornillie",
                        null,
                        null,
                        null,
                        null,
                        null,
                        null,
                        null,
                    },
                    {
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc03"),
                        null,
                        new Guid("33333333-3333-3333-3333-333333333005"),
                        new Guid("11111111-1111-1111-1111-111111111002"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2200),
                        null,
                        new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb001"),
                        "Arne.HALLEZ@student.howest.be",
                        "Arne",
                        "Hallez",
                        null,
                        null,
                        null,
                        null,
                        null,
                        null,
                        null,
                    },
                    {
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc04"),
                        null,
                        new Guid("33333333-3333-3333-3333-333333333004"),
                        new Guid("11111111-1111-1111-1111-111111111005"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2214),
                        null,
                        new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb003"),
                        "Marlies.MAENHOUT@student.howest.be",
                        "Marlies",
                        "Maenhout",
                        null,
                        null,
                        null,
                        null,
                        null,
                        null,
                        null,
                    },
                    {
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc05"),
                        null,
                        new Guid("33333333-3333-3333-3333-333333333003"),
                        new Guid("11111111-1111-1111-1111-111111111001"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2230),
                        null,
                        new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb006"),
                        "Cedric.VANWYNSBERGHE@student.howest.be",
                        "Cédric",
                        "Vanwynsberghe",
                        null,
                        null,
                        null,
                        null,
                        null,
                        null,
                        null,
                    },
                    {
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc06"),
                        "Brugge",
                        new Guid("33333333-3333-3333-3333-333333333001"),
                        new Guid("11111111-1111-1111-1111-111111111004"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2255),
                        null,
                        new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb005"),
                        "jan.jansen@example.com",
                        "Jan",
                        "Jansen",
                        null,
                        "8",
                        "+32 50 33 32 68",
                        "8200",
                        "Rijselstraat",
                        null,
                        "https://howest.be",
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "PointsOfContact",
                columns: columnsArray13,
                values: new object[,]
                {
                    {
                        new Guid("dddddddd-dddd-dddd-dddd-dddddddddd02"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2276),
                        null,
                        new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb001"),
                        "hr@unicorn.corp",
                        "+31 6 11 22 33 44",
                        "HR Support",
                        null,
                        "+31 20 111 22 33",
                        null,
                    },
                    {
                        new Guid("dddddddd-dddd-dddd-dddd-dddddddddd04"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2289),
                        null,
                        new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb003"),
                        "hr@cse.com",
                        null,
                        "HR Support",
                        null,
                        null,
                        null,
                    },
                    {
                        new Guid("dddddddd-dddd-dddd-dddd-dddddddddd05"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2295),
                        null,
                        new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb004"),
                        "hr@dgsi.fr",
                        null,
                        "HR Support",
                        null,
                        null,
                        null,
                    },
                    {
                        new Guid("dddddddd-dddd-dddd-dddd-dddddddddd06"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2300),
                        null,
                        new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb006"),
                        "hr@allied-dep.nato",
                        null,
                        "HR Support",
                        null,
                        null,
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "Documents",
                columns: columnsArray14,
                values: new object[,]
                {
                    {
                        new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeee01"),
                        "image/jpeg",
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2313),
                        null,
                        "Niels his passport",
                        "https://upload.wikimedia.org/wikipedia/commons/9/90/Belgian_Passport_2008_cover.jpg",
                        "Passport",
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                        new Guid("44444444-4444-4444-4444-444444444001"),
                        null,
                    },
                    {
                        new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeee02"),
                        "image/jpeg",
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2321),
                        null,
                        "Niels his ID card",
                        "https://m.media-amazon.com/images/I/61GpRdshKCL._AC_UF894,1000_QL80_.jpg",
                        "id-card",
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                        new Guid("44444444-4444-4444-4444-444444444002"),
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "Histories",
                columns: columnsArray15,
                values: new object[,]
                {
                    {
                        new Guid("ffffffff-ffff-ffff-ffff-ffffffffff01"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2340),
                        null,
                        "Joined IT department",
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        new Guid("55555555-5555-5555-5555-555555555001"),
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                        new DateTime(2021, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "Employment at Unicorn Gov",
                        null,
                    },
                    {
                        new Guid("ffffffff-ffff-ffff-ffff-ffffffffff02"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2350),
                        null,
                        "Graduated with honors",
                        new DateTime(2020, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        new Guid("55555555-5555-5555-5555-555555555002"),
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                        new DateTime(2018, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "MSC Computer Science",
                        null,
                    },
                    {
                        new Guid("ffffffff-ffff-ffff-ffff-ffffffffff03"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2359),
                        null,
                        "Training for first aid in offices",
                        new DateTime(2025, 9, 30, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        new Guid("55555555-5555-5555-5555-555555555003"),
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc03"),
                        new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "First Aid",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "Insights",
                columns: columnsArray16,
                values: new object[,]
                {
                    {
                        new Guid("10101010-1010-1010-1010-101010101001"),
                        "Werk ervaring",
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2370),
                        null,
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                        new Guid("66666666-6666-6666-6666-666666666001"),
                        null,
                    },
                    {
                        new Guid("10101010-1010-1010-1010-101010101002"),
                        "Behaald diploma industrieel ingenieur bouwkunde",
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2377),
                        null,
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                        new Guid("66666666-6666-6666-6666-666666666002"),
                        null,
                    },
                    {
                        new Guid("10101010-1010-1010-1010-101010101003"),
                        "Werk ervaring",
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2385),
                        null,
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                        new Guid("66666666-6666-6666-6666-666666666001"),
                        null,
                    },
                    {
                        new Guid("10101010-1010-1010-1010-101010101004"),
                        "Certificaat van de gevolgde opleiding cybersecurity",
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2391),
                        null,
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                        new Guid("66666666-6666-6666-6666-666666666003"),
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "LicensePlatePerson",
                columns: columnsArray17,
                values: new object[,]
                {
                    {
                        new Guid("12121212-1212-1212-1212-121212121201"),
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc03"),
                    },
                    {
                        new Guid("12121212-1212-1212-1212-121212121202"),
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc06"),
                    },
                    {
                        new Guid("12121212-1212-1212-1212-121212121203"),
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "PersonPosition",
                columns: columnsArray18,
                values: new object[,]
                {
                    {
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                        new Guid("88888888-8888-8888-8888-888888888003"),
                    },
                    {
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                        new Guid("88888888-8888-8888-8888-888888888004"),
                    },
                    {
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                        new Guid("88888888-8888-8888-8888-888888888002"),
                    },
                    {
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc03"),
                        new Guid("88888888-8888-8888-8888-888888888001"),
                    },
                    {
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc04"),
                        new Guid("88888888-8888-8888-8888-888888888004"),
                    },
                    {
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc05"),
                        new Guid("88888888-8888-8888-8888-888888888004"),
                    },
                    {
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc06"),
                        new Guid("88888888-8888-8888-8888-888888888004"),
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "PointsOfContact",
                columns: columnsArray13,
                values: new object[,]
                {
                    {
                        new Guid("dddddddd-dddd-dddd-dddd-dddddddddd01"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2269),
                        null,
                        new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb005"),
                        "helpdesk@unicorn.gov",
                        "+32 470 11 22 33",
                        "IT Helpdesk",
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                        "+32 2 111 22 33",
                        null,
                    },
                    {
                        new Guid("dddddddd-dddd-dddd-dddd-dddddddddd03"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2284),
                        null,
                        new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb002"),
                        "intel@mi6.gov.uk",
                        null,
                        "Intelligence",
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                        null,
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "CRM",
                table: "Relations",
                columns: columnsArray19,
                values: new object[,]
                {
                    {
                        new Guid("13131313-1313-1313-1313-131313131301"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2416),
                        null,
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                        null,
                        null,
                    },
                    {
                        new Guid("13131313-1313-1313-1313-131313131302"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2422),
                        null,
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc03"),
                        null,
                        null,
                    },
                    {
                        new Guid("13131313-1313-1313-1313-131313131303"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2428),
                        null,
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc04"),
                        null,
                        null,
                    },
                    {
                        new Guid("13131313-1313-1313-1313-131313131304"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2434),
                        null,
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc05"),
                        null,
                        null,
                    },
                    {
                        new Guid("13131313-1313-1313-1313-131313131305"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2440),
                        null,
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc03"),
                        null,
                        null,
                    },
                    {
                        new Guid("13131313-1313-1313-1313-131313131306"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2446),
                        null,
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc04"),
                        null,
                        null,
                    },
                    {
                        new Guid("13131313-1313-1313-1313-131313131307"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2452),
                        null,
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc05"),
                        null,
                        null,
                    },
                    {
                        new Guid("13131313-1313-1313-1313-131313131308"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2459),
                        null,
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc03"),
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc04"),
                        null,
                        null,
                    },
                    {
                        new Guid("13131313-1313-1313-1313-131313131309"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2465),
                        null,
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc03"),
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc05"),
                        null,
                        null,
                    },
                    {
                        new Guid("13131313-1313-1313-1313-131313131310"),
                        new DateTime(2026, 1, 18, 20, 30, 15, 306, DateTimeKind.Utc).AddTicks(2471),
                        null,
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc04"),
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc05"),
                        null,
                        null,
                    },
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_AmenityService_ServicesId",
                schema: "CRM",
                table: "AmenityService",
                column: "ServicesId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                schema: "CRM",
                table: "AspNetRoleClaims",
                column: "RoleId"
            );

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                schema: "CRM",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                schema: "CRM",
                table: "AspNetUserClaims",
                column: "UserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                schema: "CRM",
                table: "AspNetUserLogins",
                column: "UserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                schema: "CRM",
                table: "AspNetUserRoles",
                column: "RoleId"
            );

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                schema: "CRM",
                table: "AspNetUsers",
                column: "NormalizedEmail"
            );

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                schema: "CRM",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL"
            );

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentLicensePlate_LicensePlatesId",
                schema: "CRM",
                table: "DepartmentLicensePlate",
                column: "LicensePlatesId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Departments_OrganisationId",
                schema: "CRM",
                table: "Departments",
                column: "OrganisationId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Documents_PersonId",
                schema: "CRM",
                table: "Documents",
                column: "PersonId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Documents_TypeId",
                schema: "CRM",
                table: "Documents",
                column: "TypeId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Histories_HistoryTypeId",
                schema: "CRM",
                table: "Histories",
                column: "HistoryTypeId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Histories_PersonId",
                schema: "CRM",
                table: "Histories",
                column: "PersonId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Insights_PersonId",
                schema: "CRM",
                table: "Insights",
                column: "PersonId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Insights_TypeId",
                schema: "CRM",
                table: "Insights",
                column: "TypeId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_LicensePlatePerson_PeopleId",
                schema: "CRM",
                table: "LicensePlatePerson",
                column: "PeopleId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Organisations_CountryId",
                schema: "CRM",
                table: "Organisations",
                column: "CountryId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Organisations_TypeId",
                schema: "CRM",
                table: "Organisations",
                column: "TypeId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_People_ClearanceLevelId",
                schema: "CRM",
                table: "People",
                column: "ClearanceLevelId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_People_CountryId",
                schema: "CRM",
                table: "People",
                column: "CountryId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_People_DepartmentId",
                schema: "CRM",
                table: "People",
                column: "DepartmentId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_PersonPosition_PositionsId",
                schema: "CRM",
                table: "PersonPosition",
                column: "PositionsId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_PointsOfContact_DepartmentId",
                schema: "CRM",
                table: "PointsOfContact",
                column: "DepartmentId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_PointsOfContact_PersonId",
                schema: "CRM",
                table: "PointsOfContact",
                column: "PersonId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Relations_Person1Id",
                schema: "CRM",
                table: "Relations",
                column: "Person1Id"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Relations_Person2Id",
                schema: "CRM",
                table: "Relations",
                column: "Person2Id"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Relations_PersonId",
                schema: "CRM",
                table: "Relations",
                column: "PersonId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Services_CountryId",
                schema: "CRM",
                table: "Services",
                column: "CountryId"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "AmenityService", schema: "CRM");

            migrationBuilder.DropTable(name: "AspNetRoleClaims", schema: "CRM");

            migrationBuilder.DropTable(name: "AspNetUserClaims", schema: "CRM");

            migrationBuilder.DropTable(name: "AspNetUserLogins", schema: "CRM");

            migrationBuilder.DropTable(name: "AspNetUserRoles", schema: "CRM");

            migrationBuilder.DropTable(name: "AspNetUserTokens", schema: "CRM");

            migrationBuilder.DropTable(name: "DepartmentLicensePlate", schema: "CRM");

            migrationBuilder.DropTable(name: "Documents", schema: "CRM");

            migrationBuilder.DropTable(name: "Histories", schema: "CRM");

            migrationBuilder.DropTable(name: "Insights", schema: "CRM");

            migrationBuilder.DropTable(name: "LicensePlatePerson", schema: "CRM");

            migrationBuilder.DropTable(name: "PersonPosition", schema: "CRM");

            migrationBuilder.DropTable(name: "PointsOfContact", schema: "CRM");

            migrationBuilder.DropTable(name: "Relations", schema: "CRM");

            migrationBuilder.DropTable(name: "Amenities", schema: "CRM");

            migrationBuilder.DropTable(name: "Services", schema: "CRM");

            migrationBuilder.DropTable(name: "AspNetRoles", schema: "CRM");

            migrationBuilder.DropTable(name: "AspNetUsers", schema: "CRM");

            migrationBuilder.DropTable(name: "DocumentTypes", schema: "CRM");

            migrationBuilder.DropTable(name: "HistoryTypes", schema: "CRM");

            migrationBuilder.DropTable(name: "InsightTypes", schema: "CRM");

            migrationBuilder.DropTable(name: "LicensePlates", schema: "CRM");

            migrationBuilder.DropTable(name: "Positions", schema: "CRM");

            migrationBuilder.DropTable(name: "People", schema: "CRM");

            migrationBuilder.DropTable(name: "ClearanceLevels", schema: "CRM");

            migrationBuilder.DropTable(name: "Departments", schema: "CRM");

            migrationBuilder.DropTable(name: "Organisations", schema: "CRM");

            migrationBuilder.DropTable(name: "Countries", schema: "CRM");

            migrationBuilder.DropTable(name: "OrganisationTypes", schema: "CRM");
        }
    }
}
