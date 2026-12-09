using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cvitlo.Resumes.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddResumeTemplate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "template",
                schema: "resumes",
                table: "resumes",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "modern");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "template",
                schema: "resumes",
                table: "resumes");
        }
    }
}
