using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Wx1.Unicorn.Api.Pm.Core.Migrations
{
    /// <inheritdoc />
    public partial class SeedPmData : Migration
    {
        private static readonly string[] columns = new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" };

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "DocumentMeeting", schema: "Pm");

            migrationBuilder.DropTable(name: "DocumentProject", schema: "Pm");

            migrationBuilder.CreateTable(
                name: "MeetingDocument",
                schema: "Pm",
                columns: table => new
                {
                    MeetingsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DocumentsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_MeetingDocument",
                        x => new { x.MeetingsId, x.DocumentsId }
                    );
                    table.ForeignKey(
                        name: "FK_MeetingDocument_Documents_DocumentsId",
                        column: x => x.DocumentsId,
                        principalSchema: "Pm",
                        principalTable: "Documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_MeetingDocument_Meetings_MeetingsId",
                        column: x => x.MeetingsId,
                        principalSchema: "Pm",
                        principalTable: "Meetings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "ProjectDocument",
                schema: "Pm",
                columns: table => new
                {
                    ProjectsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DocumentsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_ProjectDocument",
                        x => new { x.ProjectsId, x.DocumentsId }
                    );
                    table.ForeignKey(
                        name: "FK_ProjectDocument_Documents_DocumentsId",
                        column: x => x.DocumentsId,
                        principalSchema: "Pm",
                        principalTable: "Documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_ProjectDocument_Projects_ProjectsId",
                        column: x => x.ProjectsId,
                        principalSchema: "Pm",
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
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

            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000001",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAENLDXKQkHrmWXDdlDkZN+I2VKgVXSjh2EpPl07zNFw3AitWk0WCNQID9e1/c70g3iA=="
            );

            migrationBuilder.InsertData(
                schema: "Pm",
                table: "AspNetUsers",
                columns: columnsArray,
                values: new object[]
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
                    "AQAAAAIAAYagAAAAEN7RnpjFsIdHDWNzOJlu5iW5xalYCfJPUi93wkoD3VveEksS6ARQSEBagedHYDoIFg==",
                    null,
                    false,
                    "MQJ6FFIGKZG6HDXPLT2ZKZ7RY9AK1LMN",
                    false,
                    "user",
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
                table: "ProjectStatuses",
                columns: columnsArray3,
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
                columns: columnsArray4,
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
                columns: columnsArray5,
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
                        new Guid("66666666-ffff-ffff-ffff-fffffffff003"),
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
                        new Guid("66666666-ffff-ffff-ffff-fffffffff002"),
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
                        new Guid("66666666-ffff-ffff-ffff-fffffffff001"),
                        new Guid("55555555-eeee-eeee-eeee-eeeeeeeee001"),
                        new Guid("33333333-cccc-cccc-cccc-ccccccccc001"),
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Pm",
                table: "Events",
                columns: columnsArray9,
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
                table: "ProjectDocument",
                columns: columnsArray10,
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
                        new Guid("aaaaaaaa-0000-0000-0000-000000000005"),
                        new Guid("77777777-1111-1111-1111-111111111001"),
                        "Kick-off partneroverleg",
                        new Guid("44444444-dddd-dddd-dddd-ddddddddd002"),
                        new Guid("33333333-cccc-cccc-cccc-ccccccccc002"),
                        new Guid("88888888-2222-2222-2222-222222222001"),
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
                        new Guid("aaaaaaaa-0000-0000-0000-000000000006"),
                        new Guid("77777777-1111-1111-1111-111111111002"),
                        "Virtueel overleg cyber partners",
                        new Guid("44444444-dddd-dddd-dddd-ddddddddd002"),
                        new Guid("33333333-cccc-cccc-cccc-ccccccccc002"),
                        null,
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
                        new Guid("aaaaaaaa-0000-0000-0000-000000000007"),
                        new Guid("77777777-1111-1111-1111-111111111001"),
                        "Classified planning session",
                        new Guid("44444444-dddd-dddd-dddd-ddddddddd001"),
                        new Guid("33333333-cccc-cccc-cccc-ccccccccc001"),
                        new Guid("88888888-2222-2222-2222-222222222001"),
                        new Guid("22222222-bbbb-bbbb-bbbb-bbbbbbbbb002"),
                        new DateTime(2025, 5, 5, 9, 0, 0, 0, DateTimeKind.Utc),
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Pm",
                table: "MeetingDocument",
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
                name: "IX_MeetingDocument_DocumentsId",
                schema: "Pm",
                table: "MeetingDocument",
                column: "DocumentsId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_ProjectDocument_DocumentsId",
                schema: "Pm",
                table: "ProjectDocument",
                column: "DocumentsId"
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
        private static readonly string[] columnsArray9 = new[]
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
        private static readonly string[] columnsArray10 = new[] { "DocumentsId", "ProjectsId" };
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
                    "HostId",
                    "MeetingTypeId",
                    "Name",
                    "ProgressStatusId",
                    "RequestStatusId",
                    "RoomId",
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
        private static readonly string[] keyColumnsArray = new[] { "MeetingsId", "TopicsId" };
        private static readonly string[] keyColumnsArray0 = new[] { "ProjectsId", "TopicsId" };

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "MeetingDocument", schema: "Pm");

            migrationBuilder.DropTable(name: "ProjectDocument", schema: "Pm");

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "AspNetUserRoles",
                keyColumns: keyColumns,
                keyValues: new object[]
                {
                    "00000000-0000-0000-0000-000000000001",
                    "00000000-0000-0000-0000-000000000001",
                }
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "AspNetUserRoles",
                keyColumns: keyColumns,
                keyValues: new object[]
                {
                    "00000000-0000-0000-0000-000000000002",
                    "00000000-0000-0000-0000-000000000002",
                }
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Documents",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-6666-6666-6666-666666666001")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Documents",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-6666-6666-6666-666666666002")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Documents",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-6666-6666-6666-666666666003")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Documents",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-6666-6666-6666-666666666004")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "MeetingRooms",
                keyColumn: "Id",
                keyValue: new Guid("88888888-2222-2222-2222-222222222002")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "MeetingTopic",
                keyColumns: keyColumnsArray,
                keyValues: new object[]
                {
                    new Guid("ffffffff-9999-9999-9999-999999999001"),
                    new Guid("aaaaaaaa-4444-4444-4444-444444444001"),
                }
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "MeetingTopic",
                keyColumns: keyColumnsArray,
                keyValues: new object[]
                {
                    new Guid("ffffffff-9999-9999-9999-999999999001"),
                    new Guid("aaaaaaaa-4444-4444-4444-444444444003"),
                }
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "ProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("44444444-dddd-dddd-dddd-ddddddddd004")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "ProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("44444444-dddd-dddd-dddd-ddddddddd005")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "ProjectStatuses",
                keyColumn: "Id",
                keyValue: new Guid("66666666-ffff-ffff-ffff-fffffffff004")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "ProjectTopic",
                keyColumns: keyColumnsArray0,
                keyValues: new object[]
                {
                    new Guid("dddddddd-7777-7777-7777-777777777001"),
                    new Guid("aaaaaaaa-4444-4444-4444-444444444001"),
                }
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "ProjectTopic",
                keyColumns: keyColumnsArray0,
                keyValues: new object[]
                {
                    new Guid("dddddddd-7777-7777-7777-777777777001"),
                    new Guid("aaaaaaaa-4444-4444-4444-444444444002"),
                }
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "RequestStatuses",
                keyColumn: "Id",
                keyValue: new Guid("33333333-cccc-cccc-cccc-ccccccccc003")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Sessions",
                keyColumn: "Id",
                keyValue: new Guid("12121212-aaaa-bbbb-cccc-000000000001")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Sessions",
                keyColumn: "Id",
                keyValue: new Guid("12121212-aaaa-bbbb-cccc-000000000002")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Sessions",
                keyColumn: "Id",
                keyValue: new Guid("12121212-aaaa-bbbb-cccc-000000000003")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Sessions",
                keyColumn: "Id",
                keyValue: new Guid("12121212-aaaa-bbbb-cccc-000000000004")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Sessions",
                keyColumn: "Id",
                keyValue: new Guid("12121212-aaaa-bbbb-cccc-000000000005")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000001"
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000002"
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000002"
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "DocumentTypes",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-5555-5555-5555-555555555001")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "DocumentTypes",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-5555-5555-5555-555555555002")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Meetings",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-9999-9999-9999-999999999001")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Meetings",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-9999-9999-9999-999999999002")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Meetings",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-9999-9999-9999-999999999003")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "SessionTypes",
                keyColumn: "Id",
                keyValue: new Guid("99999999-3333-3333-3333-333333333001")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "SessionTypes",
                keyColumn: "Id",
                keyValue: new Guid("99999999-3333-3333-3333-333333333002")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Topics",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-4444-4444-4444-444444444001")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Topics",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-4444-4444-4444-444444444002")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Topics",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-4444-4444-4444-444444444003")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Events",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-8888-8888-8888-888888888001")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Events",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-8888-8888-8888-888888888002")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Events",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-8888-8888-8888-888888888003")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "MeetingRooms",
                keyColumn: "Id",
                keyValue: new Guid("88888888-2222-2222-2222-222222222001")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "MeetingTypes",
                keyColumn: "Id",
                keyValue: new Guid("77777777-1111-1111-1111-111111111001")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "MeetingTypes",
                keyColumn: "Id",
                keyValue: new Guid("77777777-1111-1111-1111-111111111002")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "SecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("22222222-bbbb-bbbb-bbbb-bbbbbbbbb001")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "SecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("22222222-bbbb-bbbb-bbbb-bbbbbbbbb002")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Projects",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-7777-7777-7777-777777777001")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Projects",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-7777-7777-7777-777777777002")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Projects",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-7777-7777-7777-777777777003")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "ClassificationLevels",
                keyColumn: "Id",
                keyValue: new Guid("11111111-aaaa-aaaa-aaaa-aaaaaaaaa001")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "ClassificationLevels",
                keyColumn: "Id",
                keyValue: new Guid("11111111-aaaa-aaaa-aaaa-aaaaaaaaa002")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "ClassificationLevels",
                keyColumn: "Id",
                keyValue: new Guid("11111111-aaaa-aaaa-aaaa-aaaaaaaaa003")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "ProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("44444444-dddd-dddd-dddd-ddddddddd001")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "ProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("44444444-dddd-dddd-dddd-ddddddddd002")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "ProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("44444444-dddd-dddd-dddd-ddddddddd003")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "ProjectStatuses",
                keyColumn: "Id",
                keyValue: new Guid("66666666-ffff-ffff-ffff-fffffffff001")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "ProjectStatuses",
                keyColumn: "Id",
                keyValue: new Guid("66666666-ffff-ffff-ffff-fffffffff002")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "ProjectStatuses",
                keyColumn: "Id",
                keyValue: new Guid("66666666-ffff-ffff-ffff-fffffffff003")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "ProjectTypes",
                keyColumn: "Id",
                keyValue: new Guid("55555555-eeee-eeee-eeee-eeeeeeeee001")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "ProjectTypes",
                keyColumn: "Id",
                keyValue: new Guid("55555555-eeee-eeee-eeee-eeeeeeeee002")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "RequestStatuses",
                keyColumn: "Id",
                keyValue: new Guid("33333333-cccc-cccc-cccc-ccccccccc001")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "RequestStatuses",
                keyColumn: "Id",
                keyValue: new Guid("33333333-cccc-cccc-cccc-ccccccccc002")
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

            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000001",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKZ/YvXHHtH2ecXLzms//IvpJX1BlKnJKcjV9ruipZQI+NmNq/REzbdQycLu3GYJbg=="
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
        }
    }
}
