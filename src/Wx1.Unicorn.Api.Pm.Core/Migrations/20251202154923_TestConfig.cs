using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wx1.Unicorn.Api.Pm.Core.Migrations
{
    /// <inheritdoc />
    public partial class TestConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Documents_DocumentTypes_TypeId",
                schema: "Pm",
                table: "Documents"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Meetings_ClassificationLevels_ClassificationLevelId",
                schema: "Pm",
                table: "Meetings"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Meetings_MeetingRooms_MeetingRoomId",
                schema: "Pm",
                table: "Meetings"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Meetings_MeetingTypes_MeetingTypeId",
                schema: "Pm",
                table: "Meetings"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Meetings_ProgressStatuses_ProgressStatusId",
                schema: "Pm",
                table: "Meetings"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Meetings_RequestStatuses_RequestStatusId",
                schema: "Pm",
                table: "Meetings"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Meetings_SecurityLevels_SecurityLevelId",
                schema: "Pm",
                table: "Meetings"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_ClassificationLevels_ClassificationLevelId",
                schema: "Pm",
                table: "Projects"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_ProgressStatuses_ProgressStatusId",
                schema: "Pm",
                table: "Projects"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_ProjectStatuses_ProjectStatusId",
                schema: "Pm",
                table: "Projects"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_ProjectTypes_ProjectTypeId",
                schema: "Pm",
                table: "Projects"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_RequestStatuses_RequestStatusId",
                schema: "Pm",
                table: "Projects"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Sessions_ProgressStatuses_ProgressStatusId",
                schema: "Pm",
                table: "Sessions"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Sessions_RequestStatuses_RequestStatusId",
                schema: "Pm",
                table: "Sessions"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Sessions_SessionTypes_SessionTypeId",
                schema: "Pm",
                table: "Sessions"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Sessions_Topics_TopicId",
                schema: "Pm",
                table: "Sessions"
            );

            migrationBuilder.DropIndex(
                name: "IX_Meetings_MeetingRoomId",
                schema: "Pm",
                table: "Meetings"
            );

            migrationBuilder.DropColumn(name: "MeetingRoomId", schema: "Pm", table: "Meetings");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "Topics",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "SessionTypes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "Sessions",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "SecurityLevels",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "RequestStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "ProjectTypes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "ProjectStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "Projects",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "ProgressStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "MeetingTypes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "Meetings",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Pm",
                table: "Meetings",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "MeetingRooms",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: ""
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "Events",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "DocumentTypes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "Documents",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "DocumentUrl",
                schema: "Pm",
                table: "Documents",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "ContentType",
                schema: "Pm",
                table: "Documents",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "ClassificationLevels",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Pm",
                table: "ClassificationLevels",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                schema: "Pm",
                table: "AspNetUsers",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                schema: "Pm",
                table: "AspNetUsers",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true
            );

            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000001",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAENCekD2mLMIoc+zFoLfN0Q/qfSyvOyS3R/RNzay0r2cUuVQoOiEkYGkYGSqxKJMW6A=="
            );

            migrationBuilder.CreateIndex(
                name: "IX_Meetings_RoomId",
                schema: "Pm",
                table: "Meetings",
                column: "RoomId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Documents_DocumentTypes_TypeId",
                schema: "Pm",
                table: "Documents",
                column: "TypeId",
                principalSchema: "Pm",
                principalTable: "DocumentTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Meetings_ClassificationLevels_ClassificationLevelId",
                schema: "Pm",
                table: "Meetings",
                column: "ClassificationLevelId",
                principalSchema: "Pm",
                principalTable: "ClassificationLevels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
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

            migrationBuilder.AddForeignKey(
                name: "FK_Meetings_MeetingTypes_MeetingTypeId",
                schema: "Pm",
                table: "Meetings",
                column: "MeetingTypeId",
                principalSchema: "Pm",
                principalTable: "MeetingTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Meetings_ProgressStatuses_ProgressStatusId",
                schema: "Pm",
                table: "Meetings",
                column: "ProgressStatusId",
                principalSchema: "Pm",
                principalTable: "ProgressStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Meetings_RequestStatuses_RequestStatusId",
                schema: "Pm",
                table: "Meetings",
                column: "RequestStatusId",
                principalSchema: "Pm",
                principalTable: "RequestStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Meetings_SecurityLevels_SecurityLevelId",
                schema: "Pm",
                table: "Meetings",
                column: "SecurityLevelId",
                principalSchema: "Pm",
                principalTable: "SecurityLevels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_ClassificationLevels_ClassificationLevelId",
                schema: "Pm",
                table: "Projects",
                column: "ClassificationLevelId",
                principalSchema: "Pm",
                principalTable: "ClassificationLevels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_ProgressStatuses_ProgressStatusId",
                schema: "Pm",
                table: "Projects",
                column: "ProgressStatusId",
                principalSchema: "Pm",
                principalTable: "ProgressStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_ProjectStatuses_ProjectStatusId",
                schema: "Pm",
                table: "Projects",
                column: "ProjectStatusId",
                principalSchema: "Pm",
                principalTable: "ProjectStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_ProjectTypes_ProjectTypeId",
                schema: "Pm",
                table: "Projects",
                column: "ProjectTypeId",
                principalSchema: "Pm",
                principalTable: "ProjectTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_RequestStatuses_RequestStatusId",
                schema: "Pm",
                table: "Projects",
                column: "RequestStatusId",
                principalSchema: "Pm",
                principalTable: "RequestStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Sessions_ProgressStatuses_ProgressStatusId",
                schema: "Pm",
                table: "Sessions",
                column: "ProgressStatusId",
                principalSchema: "Pm",
                principalTable: "ProgressStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Sessions_RequestStatuses_RequestStatusId",
                schema: "Pm",
                table: "Sessions",
                column: "RequestStatusId",
                principalSchema: "Pm",
                principalTable: "RequestStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Sessions_SessionTypes_SessionTypeId",
                schema: "Pm",
                table: "Sessions",
                column: "SessionTypeId",
                principalSchema: "Pm",
                principalTable: "SessionTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Sessions_Topics_TopicId",
                schema: "Pm",
                table: "Sessions",
                column: "TopicId",
                principalSchema: "Pm",
                principalTable: "Topics",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Documents_DocumentTypes_TypeId",
                schema: "Pm",
                table: "Documents"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Meetings_ClassificationLevels_ClassificationLevelId",
                schema: "Pm",
                table: "Meetings"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Meetings_MeetingRooms_RoomId",
                schema: "Pm",
                table: "Meetings"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Meetings_MeetingTypes_MeetingTypeId",
                schema: "Pm",
                table: "Meetings"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Meetings_ProgressStatuses_ProgressStatusId",
                schema: "Pm",
                table: "Meetings"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Meetings_RequestStatuses_RequestStatusId",
                schema: "Pm",
                table: "Meetings"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Meetings_SecurityLevels_SecurityLevelId",
                schema: "Pm",
                table: "Meetings"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_ClassificationLevels_ClassificationLevelId",
                schema: "Pm",
                table: "Projects"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_ProgressStatuses_ProgressStatusId",
                schema: "Pm",
                table: "Projects"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_ProjectStatuses_ProjectStatusId",
                schema: "Pm",
                table: "Projects"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_ProjectTypes_ProjectTypeId",
                schema: "Pm",
                table: "Projects"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_RequestStatuses_RequestStatusId",
                schema: "Pm",
                table: "Projects"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Sessions_ProgressStatuses_ProgressStatusId",
                schema: "Pm",
                table: "Sessions"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Sessions_RequestStatuses_RequestStatusId",
                schema: "Pm",
                table: "Sessions"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Sessions_SessionTypes_SessionTypeId",
                schema: "Pm",
                table: "Sessions"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Sessions_Topics_TopicId",
                schema: "Pm",
                table: "Sessions"
            );

            migrationBuilder.DropIndex(name: "IX_Meetings_RoomId", schema: "Pm", table: "Meetings");

            migrationBuilder.DropColumn(name: "Name", schema: "Pm", table: "MeetingRooms");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "Topics",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "SessionTypes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "Sessions",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "SecurityLevels",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "RequestStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "ProjectTypes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "ProjectStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "Projects",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "ProgressStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "MeetingTypes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "Meetings",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200
            );

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Pm",
                table: "Meetings",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true
            );

            migrationBuilder.AddColumn<Guid>(
                name: "MeetingRoomId",
                schema: "Pm",
                table: "Meetings",
                type: "uniqueidentifier",
                nullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "Events",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "DocumentTypes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "Documents",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "DocumentUrl",
                schema: "Pm",
                table: "Documents",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500
            );

            migrationBuilder.AlterColumn<string>(
                name: "ContentType",
                schema: "Pm",
                table: "Documents",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Pm",
                table: "ClassificationLevels",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100
            );

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Pm",
                table: "ClassificationLevels",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                schema: "Pm",
                table: "AspNetUsers",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256
            );

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                schema: "Pm",
                table: "AspNetUsers",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256
            );

            migrationBuilder.UpdateData(
                schema: "Pm",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000000-0000-0000-0000-000000000001",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAECvAJddSokCHMJOgMIOvbxCLIpBtaEvyO7VmclyTxqUpbS769PgofVr+/cv6rXywng=="
            );

            migrationBuilder.CreateIndex(
                name: "IX_Meetings_MeetingRoomId",
                schema: "Pm",
                table: "Meetings",
                column: "MeetingRoomId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Documents_DocumentTypes_TypeId",
                schema: "Pm",
                table: "Documents",
                column: "TypeId",
                principalSchema: "Pm",
                principalTable: "DocumentTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Meetings_ClassificationLevels_ClassificationLevelId",
                schema: "Pm",
                table: "Meetings",
                column: "ClassificationLevelId",
                principalSchema: "Pm",
                principalTable: "ClassificationLevels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Meetings_MeetingRooms_MeetingRoomId",
                schema: "Pm",
                table: "Meetings",
                column: "MeetingRoomId",
                principalSchema: "Pm",
                principalTable: "MeetingRooms",
                principalColumn: "Id"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Meetings_MeetingTypes_MeetingTypeId",
                schema: "Pm",
                table: "Meetings",
                column: "MeetingTypeId",
                principalSchema: "Pm",
                principalTable: "MeetingTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Meetings_ProgressStatuses_ProgressStatusId",
                schema: "Pm",
                table: "Meetings",
                column: "ProgressStatusId",
                principalSchema: "Pm",
                principalTable: "ProgressStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Meetings_RequestStatuses_RequestStatusId",
                schema: "Pm",
                table: "Meetings",
                column: "RequestStatusId",
                principalSchema: "Pm",
                principalTable: "RequestStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Meetings_SecurityLevels_SecurityLevelId",
                schema: "Pm",
                table: "Meetings",
                column: "SecurityLevelId",
                principalSchema: "Pm",
                principalTable: "SecurityLevels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_ClassificationLevels_ClassificationLevelId",
                schema: "Pm",
                table: "Projects",
                column: "ClassificationLevelId",
                principalSchema: "Pm",
                principalTable: "ClassificationLevels",
                principalColumn: "Id"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_ProgressStatuses_ProgressStatusId",
                schema: "Pm",
                table: "Projects",
                column: "ProgressStatusId",
                principalSchema: "Pm",
                principalTable: "ProgressStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_ProjectStatuses_ProjectStatusId",
                schema: "Pm",
                table: "Projects",
                column: "ProjectStatusId",
                principalSchema: "Pm",
                principalTable: "ProjectStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_ProjectTypes_ProjectTypeId",
                schema: "Pm",
                table: "Projects",
                column: "ProjectTypeId",
                principalSchema: "Pm",
                principalTable: "ProjectTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_RequestStatuses_RequestStatusId",
                schema: "Pm",
                table: "Projects",
                column: "RequestStatusId",
                principalSchema: "Pm",
                principalTable: "RequestStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Sessions_ProgressStatuses_ProgressStatusId",
                schema: "Pm",
                table: "Sessions",
                column: "ProgressStatusId",
                principalSchema: "Pm",
                principalTable: "ProgressStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Sessions_RequestStatuses_RequestStatusId",
                schema: "Pm",
                table: "Sessions",
                column: "RequestStatusId",
                principalSchema: "Pm",
                principalTable: "RequestStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Sessions_SessionTypes_SessionTypeId",
                schema: "Pm",
                table: "Sessions",
                column: "SessionTypeId",
                principalSchema: "Pm",
                principalTable: "SessionTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Sessions_Topics_TopicId",
                schema: "Pm",
                table: "Sessions",
                column: "TopicId",
                principalSchema: "Pm",
                principalTable: "Topics",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade
            );
        }
    }
}
