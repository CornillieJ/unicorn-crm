using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Wx1.Unicorn.Api.Pm.Core.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        private static readonly string[] columns = new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" };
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
        private static readonly string[] columnsArray0 = new[]
                {
                    "Id",
                    "CreatedAt",
                    "DeletedAt",
                    "Description",
                    "Name",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray1 = new[]
                {
                    "Id",
                    "AmountOfSeats",
                    "CreatedAt",
                    "DeletedAt",
                    "Description",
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
        private static readonly string[] columnsArray4 = new[]
                {
                    "Id",
                    "CreatedAt",
                    "DeletedAt",
                    "Description",
                    "Name",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray5 = new[]
                {
                    "Id",
                    "CreatedAt",
                    "DeletedAt",
                    "Description",
                    "Name",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray6 = new[] { "RoleId", "UserId" };
        private static readonly string[] columnsArray7 = new[]
                {
                    "Id",
                    "ContentType",
                    "CreatedAt",
                    "DeletedAt",
                    "Description",
                    "DocumentUrl",
                    "Name",
                    "TypeId",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray8 = new[]
                {
                    "Id",
                    "ClassificationLevelId",
                    "CreatedAt",
                    "DeletedAt",
                    "Description",
                    "GeographicZone",
                    "Name",
                    "ProgressStatusId",
                    "ProjectStatusId",
                    "ProjectTypeId",
                    "RequestStatusId",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray9 = new[] { "DocumentsId", "ProjectsId" };
        private static readonly string[] columnsArray10 = new[]
                {
                    "Id",
                    "CreatedAt",
                    "DeletedAt",
                    "Description",
                    "EndDate",
                    "Name",
                    "ProgressStatusId",
                    "ProjectId",
                    "RequestStatusId",
                    "StartDate",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray11 = new[] { "ProjectsId", "TopicsId" };
        private static readonly string[] columnsArray12 = new[]
                {
                    "Id",
                    "ClassificationLevelId",
                    "CreatedAt",
                    "DeletedAt",
                    "Description",
                    "EndDate",
                    "EventId",
                    "ExtraRequirements",
                    "MeetingRoomId",
                    "MeetingTypeId",
                    "Name",
                    "ProgressStatusId",
                    "RequestStatusId",
                    "SecurityLevelId",
                    "StartDate",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray13 = new[] { "DocumentsId", "MeetingsId" };
        private static readonly string[] columnsArray14 = new[] { "MeetingsId", "TopicsId" };
        private static readonly string[] columnsArray15 = new[]
                {
                    "Id",
                    "CreatedAt",
                    "DeletedAt",
                    "Description",
                    "EndDateTime",
                    "MeetingId",
                    "Name",
                    "ProgressStatusId",
                    "RequestStatusId",
                    "SessionTypeId",
                    "StartDateTime",
                    "TopicId",
                    "UpdatedAt",
                };

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(name: "Pm");

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                schema: "Pm",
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
                schema: "Pm",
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
                name: "ClassificationLevels",
                schema: "Pm",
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
                    table.PrimaryKey("PK_ClassificationLevels", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "DocumentTypes",
                schema: "Pm",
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
                name: "MeetingRooms",
                schema: "Pm",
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
                    AmountOfSeats = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeetingRooms", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "MeetingTypes",
                schema: "Pm",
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
                    table.PrimaryKey("PK_MeetingTypes", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "ProgressStatuses",
                schema: "Pm",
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
                    table.PrimaryKey("PK_ProgressStatuses", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "ProjectTypes",
                schema: "Pm",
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
                    table.PrimaryKey("PK_ProjectTypes", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "RequestStatuses",
                schema: "Pm",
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
                    table.PrimaryKey("PK_RequestStatuses", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "SecurityLevels",
                schema: "Pm",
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
                    table.PrimaryKey("PK_SecurityLevels", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "SessionTypes",
                schema: "Pm",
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
                    table.PrimaryKey("PK_SessionTypes", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "Topics",
                schema: "Pm",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(200)",
                        maxLength: 200,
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
                    table.PrimaryKey("PK_Topics", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                schema: "Pm",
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
                        principalSchema: "Pm",
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                schema: "Pm",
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
                        principalSchema: "Pm",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                schema: "Pm",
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
                        principalSchema: "Pm",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                schema: "Pm",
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
                        principalSchema: "Pm",
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "Pm",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                schema: "Pm",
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
                        principalSchema: "Pm",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Documents",
                schema: "Pm",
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
                        principalSchema: "Pm",
                        principalTable: "DocumentTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Projects",
                schema: "Pm",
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
                    GeographicZone = table.Column<string>(
                        type: "nvarchar(200)",
                        maxLength: 200,
                        nullable: true
                    ),
                    ProjectTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProjectStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClassificationLevelId = table.Column<Guid>(
                        type: "uniqueidentifier",
                        nullable: true
                    ),
                    RequestStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProgressStatusId = table.Column<Guid>(
                        type: "uniqueidentifier",
                        nullable: false
                    ),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Projects_ClassificationLevels_ClassificationLevelId",
                        column: x => x.ClassificationLevelId,
                        principalSchema: "Pm",
                        principalTable: "ClassificationLevels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_Projects_ProgressStatuses_ProgressStatusId",
                        column: x => x.ProgressStatusId,
                        principalSchema: "Pm",
                        principalTable: "ProgressStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_Projects_ProjectTypes_ProjectTypeId",
                        column: x => x.ProjectTypeId,
                        principalSchema: "Pm",
                        principalTable: "ProjectTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_Projects_RequestStatuses_RequestStatusId",
                        column: x => x.RequestStatusId,
                        principalSchema: "Pm",
                        principalTable: "RequestStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "DocumentProject",
                schema: "Pm",
                columns: table => new
                {
                    DocumentsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProjectsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_DocumentProject",
                        x => new { x.DocumentsId, x.ProjectsId }
                    );
                    table.ForeignKey(
                        name: "FK_DocumentProject_Documents_DocumentsId",
                        column: x => x.DocumentsId,
                        principalSchema: "Pm",
                        principalTable: "Documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_DocumentProject_Projects_ProjectsId",
                        column: x => x.ProjectsId,
                        principalSchema: "Pm",
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Events",
                schema: "Pm",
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
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProgressStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RequestStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Events_ProgressStatuses_ProgressStatusId",
                        column: x => x.ProgressStatusId,
                        principalSchema: "Pm",
                        principalTable: "ProgressStatuses",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_Events_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalSchema: "Pm",
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_Events_RequestStatuses_RequestStatusId",
                        column: x => x.RequestStatusId,
                        principalSchema: "Pm",
                        principalTable: "RequestStatuses",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "ProjectTopic",
                schema: "Pm",
                columns: table => new
                {
                    ProjectsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TopicsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectTopic", x => new { x.ProjectsId, x.TopicsId });
                    table.ForeignKey(
                        name: "FK_ProjectTopic_Projects_ProjectsId",
                        column: x => x.ProjectsId,
                        principalSchema: "Pm",
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_ProjectTopic_Topics_TopicsId",
                        column: x => x.TopicsId,
                        principalSchema: "Pm",
                        principalTable: "Topics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Meetings",
                schema: "Pm",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(200)",
                        maxLength: 200,
                        nullable: false
                    ),
                    Description = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
                        nullable: true
                    ),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExtraRequirements = table.Column<string>(
                        type: "nvarchar(2000)",
                        maxLength: 2000,
                        nullable: true
                    ),
                    MeetingTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SecurityLevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClassificationLevelId = table.Column<Guid>(
                        type: "uniqueidentifier",
                        nullable: false
                    ),
                    RequestStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProgressStatusId = table.Column<Guid>(
                        type: "uniqueidentifier",
                        nullable: false
                    ),
                    MeetingRoomId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Meetings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Meetings_ClassificationLevels_ClassificationLevelId",
                        column: x => x.ClassificationLevelId,
                        principalSchema: "Pm",
                        principalTable: "ClassificationLevels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_Meetings_Events_EventId",
                        column: x => x.EventId,
                        principalSchema: "Pm",
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_Meetings_MeetingRooms_MeetingRoomId",
                        column: x => x.MeetingRoomId,
                        principalSchema: "Pm",
                        principalTable: "MeetingRooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull
                    );
                    table.ForeignKey(
                        name: "FK_Meetings_MeetingTypes_MeetingTypeId",
                        column: x => x.MeetingTypeId,
                        principalSchema: "Pm",
                        principalTable: "MeetingTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_Meetings_ProgressStatuses_ProgressStatusId",
                        column: x => x.ProgressStatusId,
                        principalSchema: "Pm",
                        principalTable: "ProgressStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_Meetings_RequestStatuses_RequestStatusId",
                        column: x => x.RequestStatusId,
                        principalSchema: "Pm",
                        principalTable: "RequestStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_Meetings_SecurityLevels_SecurityLevelId",
                        column: x => x.SecurityLevelId,
                        principalSchema: "Pm",
                        principalTable: "SecurityLevels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "DocumentMeeting",
                schema: "Pm",
                columns: table => new
                {
                    DocumentsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MeetingsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_DocumentMeeting",
                        x => new { x.DocumentsId, x.MeetingsId }
                    );
                    table.ForeignKey(
                        name: "FK_DocumentMeeting_Documents_DocumentsId",
                        column: x => x.DocumentsId,
                        principalSchema: "Pm",
                        principalTable: "Documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_DocumentMeeting_Meetings_MeetingsId",
                        column: x => x.MeetingsId,
                        principalSchema: "Pm",
                        principalTable: "Meetings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "MeetingTopic",
                schema: "Pm",
                columns: table => new
                {
                    MeetingsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TopicsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeetingTopic", x => new { x.MeetingsId, x.TopicsId });
                    table.ForeignKey(
                        name: "FK_MeetingTopic_Meetings_MeetingsId",
                        column: x => x.MeetingsId,
                        principalSchema: "Pm",
                        principalTable: "Meetings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_MeetingTopic_Topics_TopicsId",
                        column: x => x.TopicsId,
                        principalSchema: "Pm",
                        principalTable: "Topics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Sessions",
                schema: "Pm",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(
                        type: "nvarchar(200)",
                        maxLength: 200,
                        nullable: false
                    ),
                    Description = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
                        nullable: true
                    ),
                    StartDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SessionTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MeetingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TopicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestStatusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProgressStatusId = table.Column<Guid>(
                        type: "uniqueidentifier",
                        nullable: false
                    ),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sessions_Meetings_MeetingId",
                        column: x => x.MeetingId,
                        principalSchema: "Pm",
                        principalTable: "Meetings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_Sessions_ProgressStatuses_ProgressStatusId",
                        column: x => x.ProgressStatusId,
                        principalSchema: "Pm",
                        principalTable: "ProgressStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_Sessions_RequestStatuses_RequestStatusId",
                        column: x => x.RequestStatusId,
                        principalSchema: "Pm",
                        principalTable: "RequestStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_Sessions_SessionTypes_SessionTypeId",
                        column: x => x.SessionTypeId,
                        principalSchema: "Pm",
                        principalTable: "SessionTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_Sessions_Topics_TopicId",
                        column: x => x.TopicId,
                        principalSchema: "Pm",
                        principalTable: "Topics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.InsertData(
                schema: "Pm",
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
                schema: "Pm",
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
                        "AQAAAAIAAYagAAAAELNgbn3I2x42Ho79+ikcedwBQ4G/6LxMsna/IeWt+EeAUaQYs6NbTELI1xKFJ//6Fw==",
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
                        "AQAAAAIAAYagAAAAEPm42R5OW+hSN0OLtPg9G+6v7xzcpQURMHOmdMyKWWCaYQtWLCqU2tTKJuVjnOoEbQ==",
                        null,
                        false,
                        "MQJ6FFIGKZG6HDXPLT2ZKZ7RY9AK1LMN",
                        false,
                        "user",
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Pm",
                table: "ClassificationLevels",
                columns: columnsArray0,
                values: new object[,]
                {
                    {
                        new Guid("11111111-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Publiek toegankelijke informatie",
                        "Publiek",
                        null,
                    },
                    {
                        new Guid("11111111-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Beperkte distributie binnen organisatie/partners",
                        "Vertrouwelijk",
                        null,
                    },
                    {
                        new Guid("11111111-aaaa-aaaa-aaaa-aaaaaaaaa003"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Sterk beperkte distributie, streng gecontroleerd",
                        "Geheim",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Pm",
                table: "DocumentTypes",
                columns: columnsArray0,
                values: new object[,]
                {
                    {
                        new Guid("bbbbbbbb-5555-5555-5555-555555555001"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "After Action Report",
                        "AAR – After Action Report",
                        null,
                    },
                    {
                        new Guid("bbbbbbbb-5555-5555-5555-555555555002"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Memorandum of Understanding",
                        "MOU – Memorandum of Understanding",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Pm",
                table: "MeetingRooms",
                columns: columnsArray1,
                values: new object[,]
                {
                    {
                        new Guid("88888888-2222-2222-2222-222222222001"),
                        12,
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "HQ - Room A (Secure)",
                        "HQ - Room A",
                        null,
                    },
                    {
                        new Guid("88888888-2222-2222-2222-222222222002"),
                        8,
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "HQ - Room B",
                        "HQ - Room B",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Pm",
                table: "MeetingTypes",
                columns: columnsArray2,
                values: new object[,]
                {
                    {
                        new Guid("77777777-1111-1111-1111-111111111001"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Startmeeting",
                        "Kick-off",
                        null,
                    },
                    {
                        new Guid("77777777-1111-1111-1111-111111111002"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Evaluatie en lessons learned",
                        "After Action Review",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Pm",
                table: "ProgressStatuses",
                columns: columnsArray2,
                values: new object[,]
                {
                    {
                        new Guid("44444444-dddd-dddd-dddd-ddddddddd001"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Nog te plannen",
                        "ToPlan",
                        null,
                    },
                    {
                        new Guid("44444444-dddd-dddd-dddd-ddddddddd002"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Gepland",
                        "Planned",
                        null,
                    },
                    {
                        new Guid("44444444-dddd-dddd-dddd-ddddddddd003"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Bezig",
                        "Ongoing",
                        null,
                    },
                    {
                        new Guid("44444444-dddd-dddd-dddd-ddddddddd004"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Afgewerkt",
                        "Done",
                        null,
                    },
                    {
                        new Guid("44444444-dddd-dddd-dddd-ddddddddd005"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Geannuleerd",
                        "Cancelled",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Pm",
                table: "ProjectTypes",
                columns: columnsArray3,
                values: new object[,]
                {
                    {
                        new Guid("55555555-eeee-eeee-eeee-eeeeeeeee001"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Operationele projecten met uitvoering in het veld",
                        "Operatie",
                        null,
                    },
                    {
                        new Guid("55555555-eeee-eeee-eeee-eeeeeeeee002"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Onderzoek/innovatieprojecten met partners",
                        "Innovatie",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Pm",
                table: "RequestStatuses",
                columns: columnsArray3,
                values: new object[,]
                {
                    {
                        new Guid("33333333-cccc-cccc-cccc-ccccccccc001"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "In aanvraag",
                        "Requested",
                        null,
                    },
                    {
                        new Guid("33333333-cccc-cccc-cccc-ccccccccc002"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Goedgekeurd",
                        "Approved",
                        null,
                    },
                    {
                        new Guid("33333333-cccc-cccc-cccc-ccccccccc003"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Afgewezen",
                        "Denied",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Pm",
                table: "SecurityLevels",
                columns: columnsArray4,
                values: new object[,]
                {
                    {
                        new Guid("22222222-bbbb-bbbb-bbbb-bbbbbbbbb001"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Standaard beveiliging",
                        "Low",
                        null,
                    },
                    {
                        new Guid("22222222-bbbb-bbbb-bbbb-bbbbbbbbb002"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Verhoogde beveiliging + checks",
                        "High",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Pm",
                table: "SessionTypes",
                columns: columnsArray4,
                values: new object[,]
                {
                    {
                        new Guid("99999999-3333-3333-3333-333333333001"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Informatie/briefing sessie",
                        "Briefing",
                        null,
                    },
                    {
                        new Guid("99999999-3333-3333-3333-333333333002"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Interactieve werksessie",
                        "Workshop",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Pm",
                table: "Topics",
                columns: columnsArray5,
                values: new object[,]
                {
                    {
                        new Guid("aaaaaaaa-4444-4444-4444-444444444001"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Planning, timing en deliverables",
                        "Planning",
                        null,
                    },
                    {
                        new Guid("aaaaaaaa-4444-4444-4444-444444444002"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Security, policies en maatregelen",
                        "Veiligheid",
                        null,
                    },
                    {
                        new Guid("aaaaaaaa-4444-4444-4444-444444444003"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Operationele context en uitvoering",
                        "Operaties",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Pm",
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
                schema: "Pm",
                table: "Documents",
                columns: columnsArray7,
                values: new object[,]
                {
                    {
                        new Guid("cccccccc-6666-6666-6666-666666666001"),
                        "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Template voor AAR",
                        "https://example.com/templates/aar.docx",
                        "AAR Template",
                        new Guid("bbbbbbbb-5555-5555-5555-555555555001"),
                        null,
                    },
                    {
                        new Guid("cccccccc-6666-6666-6666-666666666002"),
                        "application/pdf",
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Voorbeeld MOU (draft)",
                        "https://example.com/docs/mou-draft.pdf",
                        "MOU Draft",
                        new Guid("bbbbbbbb-5555-5555-5555-555555555002"),
                        null,
                    },
                    {
                        new Guid("cccccccc-6666-6666-6666-666666666003"),
                        "application/pdf",
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Roadmap voor gezamenlijke cyberdefensie",
                        "https://example.com/docs/cyber-roadmap.pdf",
                        "Cyber defence roadmap",
                        new Guid("bbbbbbbb-5555-5555-5555-555555555002"),
                        null,
                    },
                    {
                        new Guid("cccccccc-6666-6666-6666-666666666004"),
                        "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Eerste draft van het oefenscenario",
                        "https://example.com/docs/exercise-scenario.docx",
                        "Exercise scenario draft",
                        new Guid("bbbbbbbb-5555-5555-5555-555555555001"),
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Pm",
                table: "Projects",
                columns: columnsArray8,
                values: new object[,]
                {
                    {
                        new Guid("dddddddd-7777-7777-7777-777777777001"),
                        new Guid("11111111-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Coördinatie en voorbereiding rond bescherming van schepen",
                        "Rode Zee",
                        "Rode Zee - Maritieme bescherming",
                        new Guid("44444444-dddd-dddd-dddd-ddddddddd003"),
                        new Guid("00000000-0000-0000-0000-000000000000"),
                        new Guid("55555555-eeee-eeee-eeee-eeeeeeeee001"),
                        new Guid("33333333-cccc-cccc-cccc-ccccccccc002"),
                        null,
                    },
                    {
                        new Guid("dddddddd-7777-7777-7777-777777777002"),
                        new Guid("11111111-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Samenwerking rond cyberdefensie en kennisdeling",
                        "Europa",
                        "Cyber defence samenwerking EU",
                        new Guid("44444444-dddd-dddd-dddd-ddddddddd002"),
                        new Guid("00000000-0000-0000-0000-000000000000"),
                        new Guid("55555555-eeee-eeee-eeee-eeeeeeeee002"),
                        new Guid("33333333-cccc-cccc-cccc-ccccccccc002"),
                        null,
                    },
                    {
                        new Guid("dddddddd-7777-7777-7777-777777777003"),
                        new Guid("11111111-aaaa-aaaa-aaaa-aaaaaaaaa003"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Internationale oefening met partnerdiensten",
                        "Midden-Oosten",
                        "Joint intelligence exercise",
                        new Guid("44444444-dddd-dddd-dddd-ddddddddd001"),
                        new Guid("00000000-0000-0000-0000-000000000000"),
                        new Guid("55555555-eeee-eeee-eeee-eeeeeeeee001"),
                        new Guid("33333333-cccc-cccc-cccc-ccccccccc001"),
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Pm",
                table: "DocumentProject",
                columns: columnsArray9,
                values: new object[,]
                {
                    {
                        new Guid("cccccccc-6666-6666-6666-666666666001"),
                        new Guid("dddddddd-7777-7777-7777-777777777001"),
                    },
                    {
                        new Guid("cccccccc-6666-6666-6666-666666666003"),
                        new Guid("dddddddd-7777-7777-7777-777777777002"),
                    },
                    {
                        new Guid("cccccccc-6666-6666-6666-666666666004"),
                        new Guid("dddddddd-7777-7777-7777-777777777003"),
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Pm",
                table: "Events",
                columns: columnsArray10,
                values: new object[,]
                {
                    {
                        new Guid("eeeeeeee-8888-8888-8888-888888888001"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Voorbereiding van bilateraal overleg + agenda",
                        new DateTime(2025, 3, 27, 0, 0, 0, 0, DateTimeKind.Utc),
                        "Partner meeting voorbereiden",
                        null,
                        new Guid("dddddddd-7777-7777-7777-777777777001"),
                        null,
                        new DateTime(2025, 3, 20, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                    },
                    {
                        new Guid("eeeeeeee-8888-8888-8888-888888888002"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Voorbereiding inhoud en sprekers",
                        new DateTime(2025, 4, 20, 0, 0, 0, 0, DateTimeKind.Utc),
                        "Cyber workshop voorbereiding",
                        null,
                        new Guid("dddddddd-7777-7777-7777-777777777002"),
                        null,
                        new DateTime(2025, 4, 10, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                    },
                    {
                        new Guid("eeeeeeee-8888-8888-8888-888888888003"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Planning en scopebepaling oefening",
                        new DateTime(2025, 5, 15, 0, 0, 0, 0, DateTimeKind.Utc),
                        "Exercise planning",
                        null,
                        new Guid("dddddddd-7777-7777-7777-777777777003"),
                        null,
                        new DateTime(2025, 5, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Pm",
                table: "ProjectTopic",
                columns: columnsArray11,
                values: new object[,]
                {
                    {
                        new Guid("dddddddd-7777-7777-7777-777777777001"),
                        new Guid("aaaaaaaa-4444-4444-4444-444444444001"),
                    },
                    {
                        new Guid("dddddddd-7777-7777-7777-777777777001"),
                        new Guid("aaaaaaaa-4444-4444-4444-444444444002"),
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Pm",
                table: "Meetings",
                columns: columnsArray12,
                values: new object[,]
                {
                    {
                        new Guid("ffffffff-9999-9999-9999-999999999001"),
                        new Guid("11111111-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Kick-off meeting voor afstemming doelstellingen en planning",
                        new DateTime(2025, 3, 27, 12, 0, 0, 0, DateTimeKind.Utc),
                        new Guid("eeeeeeee-8888-8888-8888-888888888001"),
                        "Geen smartphones in de zaal",
                        new Guid("88888888-2222-2222-2222-222222222001"),
                        new Guid("77777777-1111-1111-1111-111111111001"),
                        "Kick-off partneroverleg",
                        new Guid("44444444-dddd-dddd-dddd-ddddddddd002"),
                        new Guid("33333333-cccc-cccc-cccc-ccccccccc002"),
                        new Guid("22222222-bbbb-bbbb-bbbb-bbbbbbbbb002"),
                        new DateTime(2025, 3, 27, 9, 0, 0, 0, DateTimeKind.Utc),
                        null,
                    },
                    {
                        new Guid("ffffffff-9999-9999-9999-999999999002"),
                        new Guid("11111111-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Online overleg zonder fysieke locatie",
                        new DateTime(2025, 4, 15, 15, 0, 0, 0, DateTimeKind.Utc),
                        new Guid("eeeeeeee-8888-8888-8888-888888888002"),
                        null,
                        null,
                        new Guid("77777777-1111-1111-1111-111111111002"),
                        "Virtueel overleg cyber partners",
                        new Guid("44444444-dddd-dddd-dddd-ddddddddd002"),
                        new Guid("33333333-cccc-cccc-cccc-ccccccccc002"),
                        new Guid("22222222-bbbb-bbbb-bbbb-bbbbbbbbb001"),
                        new DateTime(2025, 4, 15, 13, 0, 0, 0, DateTimeKind.Utc),
                        null,
                    },
                    {
                        new Guid("ffffffff-9999-9999-9999-999999999003"),
                        new Guid("11111111-aaaa-aaaa-aaaa-aaaaaaaaa003"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Gesloten planning met beperkte toegang",
                        new DateTime(2025, 5, 5, 11, 30, 0, 0, DateTimeKind.Utc),
                        new Guid("eeeeeeee-8888-8888-8888-888888888003"),
                        null,
                        new Guid("88888888-2222-2222-2222-222222222001"),
                        new Guid("77777777-1111-1111-1111-111111111001"),
                        "Classified planning session",
                        new Guid("44444444-dddd-dddd-dddd-ddddddddd001"),
                        new Guid("33333333-cccc-cccc-cccc-ccccccccc001"),
                        new Guid("22222222-bbbb-bbbb-bbbb-bbbbbbbbb002"),
                        new DateTime(2025, 5, 5, 9, 0, 0, 0, DateTimeKind.Utc),
                        null,
                    },
                    {
                        new Guid("ffffffff-9999-9999-9999-999999999004"),
                        new Guid("11111111-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Afstemming rollen, planning en verantwoordelijkheden (interne voorbereiding)",
                        new DateTime(2026, 1, 17, 10, 30, 0, 0, DateTimeKind.Utc),
                        new Guid("eeeeeeee-8888-8888-8888-888888888001"),
                        "Agenda vooraf doornemen",
                        new Guid("88888888-2222-2222-2222-222222222002"),
                        new Guid("77777777-1111-1111-1111-111111111001"),
                        "Pre-brief: planning & rollen",
                        new Guid("44444444-dddd-dddd-dddd-ddddddddd002"),
                        new Guid("33333333-cccc-cccc-cccc-ccccccccc002"),
                        new Guid("22222222-bbbb-bbbb-bbbb-bbbbbbbbb001"),
                        new DateTime(2026, 1, 17, 9, 0, 0, 0, DateTimeKind.Utc),
                        null,
                    },
                    {
                        new Guid("ffffffff-9999-9999-9999-999999999005"),
                        new Guid("11111111-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Januari statusupdate + open punten en next steps",
                        new DateTime(2026, 1, 23, 14, 0, 0, 0, DateTimeKind.Utc),
                        new Guid("eeeeeeee-8888-8888-8888-888888888002"),
                        null,
                        new Guid("88888888-2222-2222-2222-222222222002"),
                        new Guid("77777777-1111-1111-1111-111111111001"),
                        "Kick-off: januari statusupdate",
                        new Guid("44444444-dddd-dddd-dddd-ddddddddd002"),
                        new Guid("33333333-cccc-cccc-cccc-ccccccccc002"),
                        new Guid("22222222-bbbb-bbbb-bbbb-bbbbbbbbb001"),
                        new DateTime(2026, 1, 23, 13, 0, 0, 0, DateTimeKind.Utc),
                        null,
                    },
                    {
                        new Guid("ffffffff-9999-9999-9999-999999999006"),
                        new Guid("11111111-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Agenda finaliseren + deliverables afstemmen met partners",
                        new DateTime(2026, 1, 28, 11, 30, 0, 0, DateTimeKind.Utc),
                        new Guid("eeeeeeee-8888-8888-8888-888888888001"),
                        "Geen smartphones in de zaal",
                        new Guid("88888888-2222-2222-2222-222222222001"),
                        new Guid("77777777-1111-1111-1111-111111111002"),
                        "Afstemming partners: agenda & deliverables",
                        new Guid("44444444-dddd-dddd-dddd-ddddddddd002"),
                        new Guid("33333333-cccc-cccc-cccc-ccccccccc002"),
                        new Guid("22222222-bbbb-bbbb-bbbb-bbbbbbbbb002"),
                        new DateTime(2026, 1, 28, 10, 0, 0, 0, DateTimeKind.Utc),
                        null,
                    },
                    {
                        new Guid("ffffffff-9999-9999-9999-999999999007"),
                        new Guid("11111111-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Check-in over sprekers, topics, timing en risico’s",
                        new DateTime(2026, 2, 6, 15, 0, 0, 0, DateTimeKind.Utc),
                        new Guid("eeeeeeee-8888-8888-8888-888888888002"),
                        null,
                        null,
                        new Guid("77777777-1111-1111-1111-111111111001"),
                        "Februari check-in: cyber workshop planning",
                        new Guid("44444444-dddd-dddd-dddd-ddddddddd002"),
                        new Guid("33333333-cccc-cccc-cccc-ccccccccc002"),
                        new Guid("22222222-bbbb-bbbb-bbbb-bbbbbbbbb001"),
                        new DateTime(2026, 2, 6, 14, 0, 0, 0, DateTimeKind.Utc),
                        null,
                    },
                    {
                        new Guid("ffffffff-9999-9999-9999-999999999008"),
                        new Guid("11111111-aaaa-aaaa-aaaa-aaaaaaaaa003"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Scope review + milestones voor de oefening vastleggen",
                        new DateTime(2026, 2, 18, 11, 0, 0, 0, DateTimeKind.Utc),
                        new Guid("eeeeeeee-8888-8888-8888-888888888003"),
                        null,
                        new Guid("88888888-2222-2222-2222-222222222001"),
                        new Guid("77777777-1111-1111-1111-111111111002"),
                        "Scope review: exercise planning",
                        new Guid("44444444-dddd-dddd-dddd-ddddddddd001"),
                        new Guid("33333333-cccc-cccc-cccc-ccccccccc001"),
                        new Guid("22222222-bbbb-bbbb-bbbb-bbbbbbbbb002"),
                        new DateTime(2026, 2, 18, 9, 30, 0, 0, DateTimeKind.Utc),
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Pm",
                table: "DocumentMeeting",
                columns: columnsArray13,
                values: new object[]
                {
                    new Guid("cccccccc-6666-6666-6666-666666666002"),
                    new Guid("ffffffff-9999-9999-9999-999999999001"),
                }
            );

            migrationBuilder.InsertData(
                schema: "Pm",
                table: "MeetingTopic",
                columns: columnsArray14,
                values: new object[,]
                {
                    {
                        new Guid("ffffffff-9999-9999-9999-999999999001"),
                        new Guid("aaaaaaaa-4444-4444-4444-444444444001"),
                    },
                    {
                        new Guid("ffffffff-9999-9999-9999-999999999001"),
                        new Guid("aaaaaaaa-4444-4444-4444-444444444003"),
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Pm",
                table: "Sessions",
                columns: columnsArray15,
                values: new object[,]
                {
                    {
                        new Guid("12121212-aaaa-bbbb-cccc-000000000001"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Briefing over de operationele context en risico’s",
                        new DateTime(2025, 3, 27, 10, 0, 0, 0, DateTimeKind.Utc),
                        new Guid("ffffffff-9999-9999-9999-999999999001"),
                        "Operational briefing",
                        new Guid("44444444-dddd-dddd-dddd-ddddddddd002"),
                        new Guid("33333333-cccc-cccc-cccc-ccccccccc002"),
                        new Guid("99999999-3333-3333-3333-333333333001"),
                        new DateTime(2025, 3, 27, 9, 0, 0, 0, DateTimeKind.Utc),
                        new Guid("aaaaaaaa-4444-4444-4444-444444444003"),
                        null,
                    },
                    {
                        new Guid("12121212-aaaa-bbbb-cccc-000000000002"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Workshop om planning en acties vast te leggen",
                        new DateTime(2025, 3, 27, 11, 30, 0, 0, DateTimeKind.Utc),
                        new Guid("ffffffff-9999-9999-9999-999999999001"),
                        "Planning workshop",
                        new Guid("44444444-dddd-dddd-dddd-ddddddddd002"),
                        new Guid("33333333-cccc-cccc-cccc-ccccccccc002"),
                        new Guid("99999999-3333-3333-3333-333333333002"),
                        new DateTime(2025, 3, 27, 10, 15, 0, 0, DateTimeKind.Utc),
                        new Guid("aaaaaaaa-4444-4444-4444-444444444001"),
                        null,
                    },
                    {
                        new Guid("12121212-aaaa-bbbb-cccc-000000000003"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Overzicht actuele cyberdreigingen",
                        new DateTime(2025, 4, 15, 14, 0, 0, 0, DateTimeKind.Utc),
                        new Guid("ffffffff-9999-9999-9999-999999999002"),
                        "Cyber threat overview",
                        new Guid("44444444-dddd-dddd-dddd-ddddddddd002"),
                        new Guid("33333333-cccc-cccc-cccc-ccccccccc002"),
                        new Guid("99999999-3333-3333-3333-333333333001"),
                        new DateTime(2025, 4, 15, 13, 0, 0, 0, DateTimeKind.Utc),
                        new Guid("aaaaaaaa-4444-4444-4444-444444444002"),
                        null,
                    },
                    {
                        new Guid("12121212-aaaa-bbbb-cccc-000000000004"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Uitwerken van oefenscenario’s",
                        new DateTime(2025, 5, 5, 10, 15, 0, 0, DateTimeKind.Utc),
                        new Guid("ffffffff-9999-9999-9999-999999999003"),
                        "Scenario building",
                        new Guid("44444444-dddd-dddd-dddd-ddddddddd001"),
                        new Guid("33333333-cccc-cccc-cccc-ccccccccc001"),
                        new Guid("99999999-3333-3333-3333-333333333002"),
                        new DateTime(2025, 5, 5, 9, 0, 0, 0, DateTimeKind.Utc),
                        new Guid("aaaaaaaa-4444-4444-4444-444444444003"),
                        null,
                    },
                    {
                        new Guid("12121212-aaaa-bbbb-cccc-000000000005"),
                        new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                        null,
                        "Samenvatting en beslissingen",
                        new DateTime(2025, 5, 5, 11, 30, 0, 0, DateTimeKind.Utc),
                        new Guid("ffffffff-9999-9999-9999-999999999003"),
                        "Wrap-up & decisions",
                        new Guid("44444444-dddd-dddd-dddd-ddddddddd001"),
                        new Guid("33333333-cccc-cccc-cccc-ccccccccc001"),
                        new Guid("99999999-3333-3333-3333-333333333001"),
                        new DateTime(2025, 5, 5, 10, 30, 0, 0, DateTimeKind.Utc),
                        new Guid("aaaaaaaa-4444-4444-4444-444444444001"),
                        null,
                    },
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                schema: "Pm",
                table: "AspNetRoleClaims",
                column: "RoleId"
            );

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                schema: "Pm",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                schema: "Pm",
                table: "AspNetUserClaims",
                column: "UserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                schema: "Pm",
                table: "AspNetUserLogins",
                column: "UserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                schema: "Pm",
                table: "AspNetUserRoles",
                column: "RoleId"
            );

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                schema: "Pm",
                table: "AspNetUsers",
                column: "NormalizedEmail"
            );

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                schema: "Pm",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL"
            );

            migrationBuilder.CreateIndex(
                name: "IX_DocumentMeeting_MeetingsId",
                schema: "Pm",
                table: "DocumentMeeting",
                column: "MeetingsId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_DocumentProject_ProjectsId",
                schema: "Pm",
                table: "DocumentProject",
                column: "ProjectsId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Documents_TypeId",
                schema: "Pm",
                table: "Documents",
                column: "TypeId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Events_ProgressStatusId",
                schema: "Pm",
                table: "Events",
                column: "ProgressStatusId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Events_ProjectId",
                schema: "Pm",
                table: "Events",
                column: "ProjectId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Events_RequestStatusId",
                schema: "Pm",
                table: "Events",
                column: "RequestStatusId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Meetings_ClassificationLevelId",
                schema: "Pm",
                table: "Meetings",
                column: "ClassificationLevelId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Meetings_EventId",
                schema: "Pm",
                table: "Meetings",
                column: "EventId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Meetings_MeetingRoomId",
                schema: "Pm",
                table: "Meetings",
                column: "MeetingRoomId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Meetings_MeetingTypeId",
                schema: "Pm",
                table: "Meetings",
                column: "MeetingTypeId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Meetings_ProgressStatusId",
                schema: "Pm",
                table: "Meetings",
                column: "ProgressStatusId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Meetings_RequestStatusId",
                schema: "Pm",
                table: "Meetings",
                column: "RequestStatusId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Meetings_SecurityLevelId",
                schema: "Pm",
                table: "Meetings",
                column: "SecurityLevelId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_MeetingTopic_TopicsId",
                schema: "Pm",
                table: "MeetingTopic",
                column: "TopicsId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Projects_ClassificationLevelId",
                schema: "Pm",
                table: "Projects",
                column: "ClassificationLevelId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Projects_ProgressStatusId",
                schema: "Pm",
                table: "Projects",
                column: "ProgressStatusId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Projects_ProjectTypeId",
                schema: "Pm",
                table: "Projects",
                column: "ProjectTypeId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Projects_RequestStatusId",
                schema: "Pm",
                table: "Projects",
                column: "RequestStatusId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_ProjectTopic_TopicsId",
                schema: "Pm",
                table: "ProjectTopic",
                column: "TopicsId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_MeetingId",
                schema: "Pm",
                table: "Sessions",
                column: "MeetingId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_ProgressStatusId",
                schema: "Pm",
                table: "Sessions",
                column: "ProgressStatusId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_RequestStatusId",
                schema: "Pm",
                table: "Sessions",
                column: "RequestStatusId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_SessionTypeId",
                schema: "Pm",
                table: "Sessions",
                column: "SessionTypeId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_TopicId",
                schema: "Pm",
                table: "Sessions",
                column: "TopicId"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "AspNetRoleClaims", schema: "Pm");

            migrationBuilder.DropTable(name: "AspNetUserClaims", schema: "Pm");

            migrationBuilder.DropTable(name: "AspNetUserLogins", schema: "Pm");

            migrationBuilder.DropTable(name: "AspNetUserRoles", schema: "Pm");

            migrationBuilder.DropTable(name: "AspNetUserTokens", schema: "Pm");

            migrationBuilder.DropTable(name: "DocumentMeeting", schema: "Pm");

            migrationBuilder.DropTable(name: "DocumentProject", schema: "Pm");

            migrationBuilder.DropTable(name: "MeetingTopic", schema: "Pm");

            migrationBuilder.DropTable(name: "ProjectTopic", schema: "Pm");

            migrationBuilder.DropTable(name: "Sessions", schema: "Pm");

            migrationBuilder.DropTable(name: "AspNetRoles", schema: "Pm");

            migrationBuilder.DropTable(name: "AspNetUsers", schema: "Pm");

            migrationBuilder.DropTable(name: "Documents", schema: "Pm");

            migrationBuilder.DropTable(name: "Meetings", schema: "Pm");

            migrationBuilder.DropTable(name: "SessionTypes", schema: "Pm");

            migrationBuilder.DropTable(name: "Topics", schema: "Pm");

            migrationBuilder.DropTable(name: "DocumentTypes", schema: "Pm");

            migrationBuilder.DropTable(name: "Events", schema: "Pm");

            migrationBuilder.DropTable(name: "MeetingRooms", schema: "Pm");

            migrationBuilder.DropTable(name: "MeetingTypes", schema: "Pm");

            migrationBuilder.DropTable(name: "SecurityLevels", schema: "Pm");

            migrationBuilder.DropTable(name: "Projects", schema: "Pm");

            migrationBuilder.DropTable(name: "ClassificationLevels", schema: "Pm");

            migrationBuilder.DropTable(name: "ProgressStatuses", schema: "Pm");

            migrationBuilder.DropTable(name: "ProjectTypes", schema: "Pm");

            migrationBuilder.DropTable(name: "RequestStatuses", schema: "Pm");
        }
    }
}
