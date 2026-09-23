using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PolyCartaApi.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditColumnsToEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "date_created",
                table: "words",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTime>(
                name: "date_updated",
                table: "words",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTime>(
                name: "date_created",
                table: "languages",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.AddColumn<DateTime>(
                name: "date_updated",
                table: "languages",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "date_created",
                table: "words");

            migrationBuilder.DropColumn(
                name: "date_updated",
                table: "words");

            migrationBuilder.DropColumn(
                name: "date_created",
                table: "languages");

            migrationBuilder.DropColumn(
                name: "date_updated",
                table: "languages");
        }
    }
}
