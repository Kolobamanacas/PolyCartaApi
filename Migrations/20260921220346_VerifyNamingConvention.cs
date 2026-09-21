using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace PolyCartaApi.Migrations
{
    /// <inheritdoc />
    public partial class VerifyNamingConvention : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_words",
                table: "words");

            migrationBuilder.AddPrimaryKey(
                name: "pk_words",
                table: "words",
                column: "id");

            migrationBuilder.CreateTable(
                name: "languages",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    english_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    native_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    three_letter_iso_code = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    two_letter_iso_code = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_languages", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "languages");

            migrationBuilder.DropPrimaryKey(
                name: "pk_words",
                table: "words");

            migrationBuilder.AddPrimaryKey(
                name: "PK_words",
                table: "words",
                column: "id");
        }
    }
}
