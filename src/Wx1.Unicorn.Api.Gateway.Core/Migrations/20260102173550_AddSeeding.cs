using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Wx1.Unicorn.Api.Gateway.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddSeeding : Migration
    {
        private static readonly string[] columns = new[]
                {
                    "Id",
                    "ClassificationId",
                    "ClearanceId",
                    "CreatedAt",
                    "DeletedAt",
                    "UpdatedAt",
                };

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "Gateway",
                table: "Logistics",
                type: "nvarchar(500)",
                maxLength: 500,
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

            migrationBuilder.InsertData(
                schema: "Gateway",
                table: "ClassificationClearances",
                columns: columns,
                values: new object[,]
                {
                    {
                        new Guid("91919191-9191-9191-9191-919191919101"),
                        new Guid("92929292-9292-9292-9292-929292929201"),
                        new Guid("33333333-3333-3333-3333-333333333001"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8445),
                        null,
                        null,
                    },
                    {
                        new Guid("91919191-9191-9191-9191-919191919102"),
                        new Guid("92929292-9292-9292-9292-929292929202"),
                        new Guid("33333333-3333-3333-3333-333333333002"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8447),
                        null,
                        null,
                    },
                    {
                        new Guid("91919191-9191-9191-9191-919191919103"),
                        new Guid("92929292-9292-9292-9292-929292929203"),
                        new Guid("33333333-3333-3333-3333-333333333003"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8449),
                        null,
                        null,
                    },
                    {
                        new Guid("91919191-9191-9191-9191-919191919104"),
                        new Guid("92929292-9292-9292-9292-929292929204"),
                        new Guid("33333333-3333-3333-3333-333333333004"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8452),
                        null,
                        null,
                    },
                    {
                        new Guid("91919191-9191-9191-9191-919191919105"),
                        new Guid("92929292-9292-9292-9292-929292929205"),
                        new Guid("33333333-3333-3333-3333-333333333005"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8454),
                        null,
                        null,
                    },
                    {
                        new Guid("91919191-9191-9191-9191-919191919106"),
                        new Guid("92929292-9292-9292-9292-929292929206"),
                        new Guid("33333333-3333-3333-3333-333333333006"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8457),
                        null,
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Gateway",
                table: "Encounters",
                columns: columnsArray,
                values: new object[,]
                {
                    {
                        new Guid("12121212-1212-1212-1212-121212121201"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8461),
                        null,
                        new Guid("60606060-6060-6060-6060-606060606001"),
                        new Guid("13131313-1313-1313-1313-131313131301"),
                        null,
                    },
                    {
                        new Guid("12121212-1212-1212-1212-121212121202"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8463),
                        null,
                        new Guid("60606060-6060-6060-6060-606060606002"),
                        new Guid("13131313-1313-1313-1313-131313131302"),
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Gateway",
                table: "Locations",
                columns: columnsArray0,
                values: new object[,]
                {
                    {
                        new Guid("10101010-1010-1010-1010-101010101001"),
                        "Brussels",
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8350),
                        null,
                        50.850299999999997,
                        4.3517000000000001,
                        "[]",
                        "Radisson Collection Grand Place Brussels",
                        "47",
                        "1000",
                        "Wolvengrracht",
                        null,
                    },
                    {
                        new Guid("10101010-1010-1010-1010-101010101002"),
                        "Brussels",
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8360),
                        null,
                        50.850299999999997,
                        4.3517000000000001,
                        "[]",
                        "Hotel Le Plaza Brussels",
                        "118",
                        "1000",
                        "Adolphe Maxlaan",
                        null,
                    },
                    {
                        new Guid("10101010-1010-1010-1010-101010101003"),
                        "Roeselare",
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8363),
                        null,
                        50.865499999999997,
                        3.1305999999999998,
                        "[]",
                        "Boury Roeselare",
                        "300",
                        "8800",
                        "Rumbeeksesteenweg",
                        null,
                    },
                    {
                        new Guid("10101010-1010-1010-1010-101010101004"),
                        "Zaventem",
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8367),
                        null,
                        50.901400000000002,
                        4.4843000000000002,
                        "[]",
                        "Brussels Airport",
                        "1",
                        "1930",
                        "Avenue de l'Aéroport",
                        null,
                    },
                    {
                        new Guid("10101010-1010-1010-1010-101010101005"),
                        "Brussels",
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8370),
                        null,
                        50.8949,
                        4.3403999999999998,
                        "[]",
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
                columns: columnsArray1,
                values: new object[,]
                {
                    {
                        new Guid("40404040-4040-4040-4040-404040404001"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8401),
                        null,
                        "Standaard logistiek zonder speciale beveiligingsmaatregelen",
                        "Geen beveiliging",
                        null,
                    },
                    {
                        new Guid("40404040-4040-4040-4040-404040404002"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8402),
                        null,
                        "Algemene veiligheidscontroles en standaard protocollen",
                        "Basis beveiliging",
                        null,
                    },
                    {
                        new Guid("40404040-4040-4040-4040-404040404003"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8404),
                        null,
                        "Politiebegeleiding tijdens transport",
                        "Politie escorte",
                        null,
                    },
                    {
                        new Guid("40404040-4040-4040-4040-404040404004"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8405),
                        null,
                        "Militaire escort en beveiligingspersoneel",
                        "Militaire beveiliging",
                        null,
                    },
                    {
                        new Guid("40404040-4040-4040-4040-404040404005"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8407),
                        null,
                        "Inzet van speciale beveiligingseenheden voor hoogrisico transport",
                        "Speciale eenheden",
                        null,
                    },
                    {
                        new Guid("40404040-4040-4040-4040-404040404006"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8408),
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
                columns: columnsArray2,
                values: new object[,]
                {
                    {
                        new Guid("20202020-2020-2020-2020-202020202001"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8375),
                        null,
                        "Transport",
                        null,
                    },
                    {
                        new Guid("20202020-2020-2020-2020-202020202002"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8377),
                        null,
                        "Accommodatie",
                        null,
                    },
                    {
                        new Guid("20202020-2020-2020-2020-202020202003"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8378),
                        null,
                        "Catering",
                        null,
                    },
                    {
                        new Guid("20202020-2020-2020-2020-202020202004"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8380),
                        null,
                        "Beveiliging",
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                columns: columnsArray1,
                values: new object[,]
                {
                    {
                        new Guid("30303030-3030-3030-3030-303030303001"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8388),
                        null,
                        "Logistiek moet nog gepland worden",
                        "Te plannen",
                        null,
                    },
                    {
                        new Guid("30303030-3030-3030-3030-303030303002"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8389),
                        null,
                        "Logistiek is gepland",
                        "Gepland",
                        null,
                    },
                    {
                        new Guid("30303030-3030-3030-3030-303030303003"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8391),
                        null,
                        "Logistiek wordt voorbereid",
                        "In voorbereiding",
                        null,
                    },
                    {
                        new Guid("30303030-3030-3030-3030-303030303004"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8392),
                        null,
                        "Logistiek is klaar voor uitvoering",
                        "Klaar",
                        null,
                    },
                    {
                        new Guid("30303030-3030-3030-3030-303030303005"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8394),
                        null,
                        "Logistiek is momenteel actief",
                        "Lopend",
                        null,
                    },
                    {
                        new Guid("30303030-3030-3030-3030-303030303006"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8396),
                        null,
                        "Logistiek is afgerond",
                        "Voltooid",
                        null,
                    },
                    {
                        new Guid("30303030-3030-3030-3030-303030303007"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8397),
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
                columns: columnsArray3,
                values: new object[,]
                {
                    {
                        new Guid("50505050-5050-5050-5050-505050505001"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8417),
                        null,
                        new Guid("60606060-6060-6060-6060-606060606001"),
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                        new Guid("88888888-8888-8888-8888-888888888001"),
                        1,
                        null,
                    },
                    {
                        new Guid("50505050-5050-5050-5050-505050505002"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8420),
                        null,
                        new Guid("60606060-6060-6060-6060-606060606001"),
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                        new Guid("88888888-8888-8888-8888-888888888002"),
                        2,
                        null,
                    },
                    {
                        new Guid("50505050-5050-5050-5050-505050505003"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8423),
                        null,
                        new Guid("60606060-6060-6060-6060-606060606002"),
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
                columns: columnsArray4,
                values: new object[,]
                {
                    {
                        new Guid("70707070-7070-7070-7070-707070707001"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8428),
                        null,
                        new Guid("60606060-6060-6060-6060-606060606001"),
                        new Guid("99999999-9999-9999-9999-999999999001"),
                        null,
                    },
                    {
                        new Guid("70707070-7070-7070-7070-707070707002"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8431),
                        null,
                        new Guid("60606060-6060-6060-6060-606060606002"),
                        new Guid("99999999-9999-9999-9999-999999999004"),
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Gateway",
                table: "PersonProjects",
                columns: columnsArray5,
                values: new object[,]
                {
                    {
                        new Guid("80808080-8080-8080-8080-808080808001"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8435),
                        null,
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                        new Guid("90909090-9090-9090-9090-909090909001"),
                        null,
                    },
                    {
                        new Guid("80808080-8080-8080-8080-808080808002"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8437),
                        null,
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                        new Guid("90909090-9090-9090-9090-909090909001"),
                        null,
                    },
                    {
                        new Guid("80808080-8080-8080-8080-808080808003"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8440),
                        null,
                        new Guid("cccccccc-cccc-cccc-cccc-cccccccccc03"),
                        new Guid("90909090-9090-9090-9090-909090909002"),
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Gateway",
                table: "Logistics",
                columns: columnsArray6,
                values: new object[,]
                {
                    {
                        new Guid("14141414-1414-1414-1414-141414141401"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8532),
                        null,
                        "VIP transport met beveiliging",
                        new DateTime(2026, 1, 4, 18, 35, 50, 260, DateTimeKind.Local).AddTicks(
                            8524
                        ),
                        new Guid("10101010-1010-1010-1010-101010101003"),
                        "Vereist politie escorte en beveiligde voertuig. Contacteer 24u voor vertrek.",
                        null,
                        250.00m,
                        new Guid("30303030-3030-3030-3030-303030303002"),
                        new Guid("40404040-4040-4040-4040-404040404003"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa003"),
                        new DateTime(2026, 1, 3, 18, 35, 50, 260, DateTimeKind.Local).AddTicks(
                            8471
                        ),
                        new Guid("10101010-1010-1010-1010-101010101001"),
                        new Guid("20202020-2020-2020-2020-202020202001"),
                        null,
                    },
                    {
                        new Guid("14141414-1414-1414-1414-141414141402"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8541),
                        null,
                        "Executive suite met ontbijt en beveiliging",
                        new DateTime(2026, 1, 7, 18, 35, 50, 260, DateTimeKind.Local).AddTicks(
                            8536
                        ),
                        new Guid("10101010-1010-1010-1010-101010101002"),
                        "Speciale eenheden beveiliging 24/7. Suite op top verdiep met panoramisch uitzicht.",
                        null,
                        1200.00m,
                        new Guid("30303030-3030-3030-3030-303030303001"),
                        new Guid("40404040-4040-4040-4040-404040404005"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                        new DateTime(2026, 1, 5, 18, 35, 50, 260, DateTimeKind.Local).AddTicks(
                            8534
                        ),
                        new Guid("10101010-1010-1010-1010-101010101002"),
                        new Guid("20202020-2020-2020-2020-202020202002"),
                        null,
                    },
                    {
                        new Guid("14141414-1414-1414-1414-141414141403"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8550),
                        null,
                        "Lunch meeting voor 4 personen in exclusief restaurant",
                        new DateTime(2026, 1, 4, 18, 35, 50, 260, DateTimeKind.Local).AddTicks(
                            8544
                        ),
                        new Guid("10101010-1010-1010-1010-101010101003"),
                        "Menu al geselecteerd. Dieetwensen: 1 vegetarisch, 1 glutenvrij. Reservering onder naam 'Project Unicorn'.",
                        null,
                        350.00m,
                        new Guid("30303030-3030-3030-3030-303030303004"),
                        new Guid("40404040-4040-4040-4040-404040404002"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa004"),
                        new DateTime(2026, 1, 4, 18, 35, 50, 260, DateTimeKind.Local).AddTicks(
                            8542
                        ),
                        new Guid("10101010-1010-1010-1010-101010101003"),
                        new Guid("20202020-2020-2020-2020-202020202003"),
                        null,
                    },
                    {
                        new Guid("14141414-1414-1414-1414-141414141404"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8559),
                        null,
                        "Pickup van Brussels Airport met beveiligde transport",
                        new DateTime(2026, 1, 6, 18, 35, 50, 260, DateTimeKind.Local).AddTicks(
                            8553
                        ),
                        new Guid("10101010-1010-1010-1010-101010101001"),
                        "Vlucht BA847 om 14:30. Chauffeur wacht bij aankomsthal met naambord. Bagage limiet: 2 koffers per persoon.",
                        null,
                        180.00m,
                        new Guid("30303030-3030-3030-3030-303030303002"),
                        new Guid("40404040-4040-4040-4040-404040404003"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa003"),
                        new DateTime(2026, 1, 6, 18, 35, 50, 260, DateTimeKind.Local).AddTicks(
                            8551
                        ),
                        new Guid("10101010-1010-1010-1010-101010101004"),
                        new Guid("20202020-2020-2020-2020-202020202001"),
                        null,
                    },
                    {
                        new Guid("14141414-1414-1414-1414-141414141405"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8568),
                        null,
                        "tour door Brussel met professionele gids",
                        new DateTime(2026, 1, 7, 18, 35, 50, 260, DateTimeKind.Local).AddTicks(
                            8562
                        ),
                        new Guid("10101010-1010-1010-1010-101010101001"),
                        "Gids spreekt Engels en Nederlands. Tour duurt 3 uur. Focus op historische centrum en EU instellingen.",
                        null,
                        450.00m,
                        new Guid("30303030-3030-3030-3030-303030303004"),
                        new Guid("40404040-4040-4040-4040-404040404002"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                        new DateTime(2026, 1, 7, 18, 35, 50, 260, DateTimeKind.Local).AddTicks(
                            8560
                        ),
                        new Guid("10101010-1010-1010-1010-101010101001"),
                        new Guid("20202020-2020-2020-2020-202020202004"),
                        null,
                    },
                    {
                        new Guid("14141414-1414-1414-1414-141414141406"),
                        new DateTime(2026, 1, 2, 17, 35, 50, 260, DateTimeKind.Utc).AddTicks(8720),
                        null,
                        "Bezoek aan Atomium met skip-the-line tickets",
                        new DateTime(2026, 1, 8, 18, 35, 50, 260, DateTimeKind.Local).AddTicks(
                            8715
                        ),
                        new Guid("10101010-1010-1010-1010-101010101005"),
                        "Tickets reeds aangekocht. Ontmoetingspunt: ingang Atomium om 10:00. Duur bezoek: 2 uur.",
                        null,
                        85.00m,
                        new Guid("30303030-3030-3030-3030-303030303004"),
                        new Guid("40404040-4040-4040-4040-404040404001"),
                        new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa004"),
                        new DateTime(2026, 1, 8, 18, 35, 50, 260, DateTimeKind.Local).AddTicks(
                            8712
                        ),
                        new Guid("10101010-1010-1010-1010-101010101001"),
                        new Guid("20202020-2020-2020-2020-202020202003"),
                        null,
                    },
                }
            );

            migrationBuilder.InsertData(
                schema: "Gateway",
                table: "LogisticMeetingAttendee",
                columns: columnsArray7,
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
        }

        private static readonly string[] keyColumns = new[] { "AttendeesId", "LogisticsId" };
        private static readonly string[] columnsArray = new[]
                {
                    "Id",
                    "CreatedAt",
                    "DeletedAt",
                    "MeetingId",
                    "RelationId",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray0 = new[]
                {
                    "Id",
                    "City",
                    "CreatedAt",
                    "DeletedAt",
                    "Latitude",
                    "Longitude",
                    "MeetingIds",
                    "Name",
                    "Number",
                    "PostalCode",
                    "Street",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray1 = new[]
                {
                    "Id",
                    "CreatedAt",
                    "DeletedAt",
                    "Description",
                    "Name",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray2 = new[] { "Id", "CreatedAt", "DeletedAt", "Name", "UpdatedAt" };
        private static readonly string[] columnsArray3 = new[]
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
        private static readonly string[] columnsArray4 = new[]
                {
                    "Id",
                    "CreatedAt",
                    "DeletedAt",
                    "MeetingId",
                    "OrganisationId",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray5 = new[]
                {
                    "Id",
                    "CreatedAt",
                    "DeletedAt",
                    "PersonId",
                    "ProjectId",
                    "UpdatedAt",
                };
        private static readonly string[] columnsArray6 = new[]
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
        private static readonly string[] columnsArray7 = new[] { "AttendeesId", "LogisticsId" };
        private static readonly string[] keyColumnsArray = new[] { "AttendeesId", "LogisticsId" };
        private static readonly string[] keyColumnsArray0 = new[] { "AttendeesId", "LogisticsId" };

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "ClassificationClearances",
                keyColumn: "Id",
                keyValue: new Guid("91919191-9191-9191-9191-919191919101")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "ClassificationClearances",
                keyColumn: "Id",
                keyValue: new Guid("91919191-9191-9191-9191-919191919102")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "ClassificationClearances",
                keyColumn: "Id",
                keyValue: new Guid("91919191-9191-9191-9191-919191919103")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "ClassificationClearances",
                keyColumn: "Id",
                keyValue: new Guid("91919191-9191-9191-9191-919191919104")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "ClassificationClearances",
                keyColumn: "Id",
                keyValue: new Guid("91919191-9191-9191-9191-919191919105")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "ClassificationClearances",
                keyColumn: "Id",
                keyValue: new Guid("91919191-9191-9191-9191-919191919106")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "Encounters",
                keyColumn: "Id",
                keyValue: new Guid("12121212-1212-1212-1212-121212121201")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "Encounters",
                keyColumn: "Id",
                keyValue: new Guid("12121212-1212-1212-1212-121212121202")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "LogisticMeetingAttendee",
                keyColumns: keyColumns,
                keyValues: new object[]
                {
                    new Guid("50505050-5050-5050-5050-505050505001"),
                    new Guid("14141414-1414-1414-1414-141414141401"),
                }
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "LogisticMeetingAttendee",
                keyColumns: keyColumns,
                keyValues: new object[]
                {
                    new Guid("50505050-5050-5050-5050-505050505001"),
                    new Guid("14141414-1414-1414-1414-141414141404"),
                }
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "LogisticMeetingAttendee",
                keyColumns: keyColumnsArray,
                keyValues: new object[]
                {
                    new Guid("50505050-5050-5050-5050-505050505002"),
                    new Guid("14141414-1414-1414-1414-141414141402"),
                }
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "LogisticMeetingAttendee",
                keyColumns: keyColumnsArray,
                keyValues: new object[]
                {
                    new Guid("50505050-5050-5050-5050-505050505002"),
                    new Guid("14141414-1414-1414-1414-141414141405"),
                }
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "LogisticMeetingAttendee",
                keyColumns: keyColumnsArray0,
                keyValues: new object[]
                {
                    new Guid("50505050-5050-5050-5050-505050505003"),
                    new Guid("14141414-1414-1414-1414-141414141403"),
                }
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "LogisticMeetingAttendee",
                keyColumns: keyColumnsArray0,
                keyValues: new object[]
                {
                    new Guid("50505050-5050-5050-5050-505050505003"),
                    new Guid("14141414-1414-1414-1414-141414141406"),
                }
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("40404040-4040-4040-4040-404040404001")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("40404040-4040-4040-4040-404040404002")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("40404040-4040-4040-4040-404040404003")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("40404040-4040-4040-4040-404040404004")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("40404040-4040-4040-4040-404040404005")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "LogisticSecurityLevels",
                keyColumn: "Id",
                keyValue: new Guid("40404040-4040-4040-4040-404040404006")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303003")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303005")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303006")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303007")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "MeetingHosts",
                keyColumn: "Id",
                keyValue: new Guid("70707070-7070-7070-7070-707070707001")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "MeetingHosts",
                keyColumn: "Id",
                keyValue: new Guid("70707070-7070-7070-7070-707070707002")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "PersonProjects",
                keyColumn: "Id",
                keyValue: new Guid("80808080-8080-8080-8080-808080808001")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "PersonProjects",
                keyColumn: "Id",
                keyValue: new Guid("80808080-8080-8080-8080-808080808002")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "PersonProjects",
                keyColumn: "Id",
                keyValue: new Guid("80808080-8080-8080-8080-808080808003")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "Logistics",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141401")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "Logistics",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141402")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "Logistics",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141403")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "Logistics",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141404")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "Logistics",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141405")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "Logistics",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141406")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "MeetingAttendees",
                keyColumn: "Id",
                keyValue: new Guid("50505050-5050-5050-5050-505050505001")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "MeetingAttendees",
                keyColumn: "Id",
                keyValue: new Guid("50505050-5050-5050-5050-505050505002")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "MeetingAttendees",
                keyColumn: "Id",
                keyValue: new Guid("50505050-5050-5050-5050-505050505003")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101001")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101002")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101003")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101004")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "Locations",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101005")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "LogisticTypes",
                keyColumn: "Id",
                keyValue: new Guid("20202020-2020-2020-2020-202020202001")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "LogisticTypes",
                keyColumn: "Id",
                keyValue: new Guid("20202020-2020-2020-2020-202020202002")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "LogisticTypes",
                keyColumn: "Id",
                keyValue: new Guid("20202020-2020-2020-2020-202020202003")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "LogisticTypes",
                keyColumn: "Id",
                keyValue: new Guid("20202020-2020-2020-2020-202020202004")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303001")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303002")
            );

            migrationBuilder.DeleteData(
                schema: "Gateway",
                table: "LogisticsProgressStatuses",
                keyColumn: "Id",
                keyValue: new Guid("30303030-3030-3030-3030-303030303004")
            );

            migrationBuilder.DropColumn(name: "Description", schema: "Gateway", table: "Logistics");

            migrationBuilder.UpdateData(
                schema: "Gateway",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000001",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEImlcEOsiu7MvCSBMIRD7DSsRNuRGggmKduk4JE4WmICTqV350bJxy2II+E3qp7vAg=="
            );
        }
    }
}
