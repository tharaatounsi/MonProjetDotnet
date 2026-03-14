using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace recrutementapp.Migrations
{
    /// <inheritdoc />
    public partial class AddResumeAndMeetingToApplication : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "MeetingDate",
                table: "Applications",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MeetingLink",
                table: "Applications",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "ResumePath",
                table: "Applications",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MeetingDate",
                table: "Applications");

            migrationBuilder.DropColumn(
                name: "MeetingLink",
                table: "Applications");

            migrationBuilder.DropColumn(
                name: "ResumePath",
                table: "Applications");
        }
    }
}
