using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Wx1.Unicorn.Api.Pm.Core.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdditionalMeetings : Migration
    {
        private static readonly string[] columns = new[]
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

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000001",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEC7DKTM5Q28mc8M7OBKjM3E1llCK5djdiSWVhNfNexBqYqZ132iZIcwQppxYVcCySg=="
            );

            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000002",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAENW+lVR9qLMlHEBFtjHiJXGqDIJB/HrV9PQC0ptKnIAjL4VnBPrOo/iaCsJUqhSccg=="
            );

            migrationBuilder.InsertData(
                schema: "Pm",
                table: "Meetings",
                columns: columns,
                values: new object[,]
                {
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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Meetings",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-9999-9999-9999-999999999004")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Meetings",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-9999-9999-9999-999999999005")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Meetings",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-9999-9999-9999-999999999006")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Meetings",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-9999-9999-9999-999999999007")
            );

            migrationBuilder.DeleteData(
                schema: "Pm",
                table: "Meetings",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-9999-9999-9999-999999999008")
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
        }
    }
}
