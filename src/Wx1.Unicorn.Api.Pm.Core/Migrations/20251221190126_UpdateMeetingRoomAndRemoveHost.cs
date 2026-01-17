using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wx1.Unicorn.Api.Pm.Core.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMeetingRoomAndRemoveHost : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Meetings_MeetingRooms_RoomId",
                schema: "Pm",
                table: "Meetings"
            );

            migrationBuilder.DropColumn(name: "HostId", schema: "Pm", table: "Meetings");

            migrationBuilder.RenameColumn(
                name: "RoomId",
                schema: "Pm",
                table: "Meetings",
                newName: "MeetingRoomId"
            );

            migrationBuilder.RenameIndex(
                name: "IX_Meetings_RoomId",
                schema: "Pm",
                table: "Meetings",
                newName: "IX_Meetings_MeetingRoomId"
            );

            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000001",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEIu/xfnazM9e6/pxwaP4J9ZxZkHhEAHDZ8ZzZRdjbUQXjQbkGs4uEenrUTgjRATF3g=="
            );

            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000002",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMyuhQ0GuX0/ezuU5mPGIsYEGB3O21tUyNm4OJPyMavhfDUDlAtYpN/O4iDjwvsitQ=="
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Meetings_MeetingRooms_MeetingRoomId",
                schema: "Pm",
                table: "Meetings",
                column: "MeetingRoomId",
                principalSchema: "Pm",
                principalTable: "MeetingRooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Meetings_MeetingRooms_MeetingRoomId",
                schema: "Pm",
                table: "Meetings"
            );

            migrationBuilder.RenameColumn(
                name: "MeetingRoomId",
                schema: "Pm",
                table: "Meetings",
                newName: "RoomId"
            );

            migrationBuilder.RenameIndex(
                name: "IX_Meetings_MeetingRoomId",
                schema: "Pm",
                table: "Meetings",
                newName: "IX_Meetings_RoomId"
            );

            migrationBuilder.AddColumn<Guid>(
                name: "HostId",
                schema: "Pm",
                table: "Meetings",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000")
            );

            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000001",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMs3pg0sTsn0xCNAGEP3Y3quiZig58eHr0DiKcdt6nTny6FQUgzU9+grvQLvK7+gEg=="
            );

            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000002",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAECYjKZujg/pV4v6df1ZeyP1B6+X2iQBOICxwvPpPttINFxA/Etsw63cbtxj/qyWeXA=="
            );

            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "Meetings",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-9999-9999-9999-999999999001"),
                column: "HostId",
                value: new Guid("aaaaaaaa-0000-0000-0000-000000000005")
            );

            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "Meetings",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-9999-9999-9999-999999999002"),
                column: "HostId",
                value: new Guid("aaaaaaaa-0000-0000-0000-000000000006")
            );

            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "Meetings",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-9999-9999-9999-999999999003"),
                column: "HostId",
                value: new Guid("aaaaaaaa-0000-0000-0000-000000000007")
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Meetings_MeetingRooms_RoomId",
                schema: "Pm",
                table: "Meetings",
                column: "RoomId",
                principalSchema: "Pm",
                principalTable: "MeetingRooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull
            );
        }
    }
}
