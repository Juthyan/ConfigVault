using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConfigVault.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddConfigVersionFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ActivatedAt",
                table: "ConfigVersions",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ApprovedAt",
                table: "ConfigVersions",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ArchivedAt",
                table: "ConfigVersions",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Content",
                table: "ConfigVersions",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CreatedAt",
                table: "ConfigVersions",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<string>(
                name: "Key",
                table: "ConfigVersions",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "RejectedAt",
                table: "ConfigVersions",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VersionNumber",
                table: "ConfigVersions",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActivatedAt",
                table: "ConfigVersions");

            migrationBuilder.DropColumn(
                name: "ApprovedAt",
                table: "ConfigVersions");

            migrationBuilder.DropColumn(
                name: "ArchivedAt",
                table: "ConfigVersions");

            migrationBuilder.DropColumn(
                name: "Content",
                table: "ConfigVersions");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "ConfigVersions");

            migrationBuilder.DropColumn(
                name: "Key",
                table: "ConfigVersions");

            migrationBuilder.DropColumn(
                name: "RejectedAt",
                table: "ConfigVersions");

            migrationBuilder.DropColumn(
                name: "VersionNumber",
                table: "ConfigVersions");
        }
    }
}
