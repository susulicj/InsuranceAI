using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InsuranceAI.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDocumentChunkMetadata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PageNumber",
                table: "DocumentChunks");

            migrationBuilder.AddColumn<bool>(
                name: "ContainsTable",
                table: "DocumentChunks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ContainsText",
                table: "DocumentChunks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Headings",
                table: "DocumentChunks",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PageNumbers",
                table: "DocumentChunks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContainsTable",
                table: "DocumentChunks");

            migrationBuilder.DropColumn(
                name: "ContainsText",
                table: "DocumentChunks");

            migrationBuilder.DropColumn(
                name: "Headings",
                table: "DocumentChunks");

            migrationBuilder.DropColumn(
                name: "PageNumbers",
                table: "DocumentChunks");

            migrationBuilder.AddColumn<int>(
                name: "PageNumber",
                table: "DocumentChunks",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
