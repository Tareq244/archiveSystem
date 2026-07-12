using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace archiveSystem.Migrations
{
    /// <inheritdoc />
    public partial class addUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attachments_Types_TypeId",
                table: "Attachments");

            migrationBuilder.DeleteData(
                table: "Types",
                keyColumn: "TypeId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Types",
                keyColumn: "TypeId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Types",
                keyColumn: "TypeId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Types",
                keyColumn: "TypeId",
                keyValue: 8);

            migrationBuilder.DropColumn(
                name: "MimeType",
                table: "Attachments");

            migrationBuilder.AlterColumn<string>(
                name: "IconClass",
                table: "Types",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Attachments",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Attachments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                table: "Attachments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "Attachments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Firstname = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Lastname = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.UpdateData(
                table: "Types",
                keyColumn: "TypeId",
                keyValue: 1,
                column: "IconClass",
                value: "fa-folder");

            migrationBuilder.UpdateData(
                table: "Types",
                keyColumn: "TypeId",
                keyValue: 2,
                column: "IconClass",
                value: "fa-file");

            migrationBuilder.UpdateData(
                table: "Types",
                keyColumn: "TypeId",
                keyValue: 3,
                column: "IconClass",
                value: "fa-image");

            migrationBuilder.UpdateData(
                table: "Types",
                keyColumn: "TypeId",
                keyValue: 4,
                columns: new[] { "IconClass", "TypeName" },
                values: new object[] { "fa-file-pdf", "Document" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "CreatedAt", "CreatedBy", "DeletedAt", "DeletedBy", "Email", "Firstname", "IsDeleted", "Lastname", "Password", "UpdatedAt", "UpdatedBy" },
                values: new object[] { 1, new DateTime(2026, 7, 12, 7, 24, 16, 439, DateTimeKind.Utc).AddTicks(4130), null, null, null, "admin@example.com", "Admin", false, "User", "admin123", null, null });

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_IsDeleted",
                table: "Attachments",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_Level",
                table: "Attachments",
                column: "Level");

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_ParentId_TypeId_IsDeleted",
                table: "Attachments",
                columns: new[] { "ParentId", "TypeId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Attachments_Types_TypeId",
                table: "Attachments",
                column: "TypeId",
                principalTable: "Types",
                principalColumn: "TypeId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attachments_Types_TypeId",
                table: "Attachments");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Attachments_IsDeleted",
                table: "Attachments");

            migrationBuilder.DropIndex(
                name: "IX_Attachments_Level",
                table: "Attachments");

            migrationBuilder.DropIndex(
                name: "IX_Attachments_ParentId_TypeId_IsDeleted",
                table: "Attachments");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Attachments");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "Attachments");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Attachments");

            migrationBuilder.AlterColumn<string>(
                name: "IconClass",
                table: "Types",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Attachments",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MimeType",
                table: "Attachments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Types",
                keyColumn: "TypeId",
                keyValue: 1,
                column: "IconClass",
                value: "fas fa-folder");

            migrationBuilder.UpdateData(
                table: "Types",
                keyColumn: "TypeId",
                keyValue: 2,
                column: "IconClass",
                value: "fas fa-file");

            migrationBuilder.UpdateData(
                table: "Types",
                keyColumn: "TypeId",
                keyValue: 3,
                column: "IconClass",
                value: "fas fa-image");

            migrationBuilder.UpdateData(
                table: "Types",
                keyColumn: "TypeId",
                keyValue: 4,
                columns: new[] { "IconClass", "TypeName" },
                values: new object[] { "fas fa-file-pdf", "PDF" });

            migrationBuilder.InsertData(
                table: "Types",
                columns: new[] { "TypeId", "IconClass", "TypeName" },
                values: new object[,]
                {
                    { 5, "fas fa-file-word", "Word" },
                    { 6, "fas fa-file-excel", "Excel" },
                    { 7, "fas fa-video", "Video" },
                    { 8, "fas fa-music", "Audio" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Attachments_Types_TypeId",
                table: "Attachments",
                column: "TypeId",
                principalTable: "Types",
                principalColumn: "TypeId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
