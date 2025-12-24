using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RedCross.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ChangedJmbg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PersonalData_JMBG",
                table: "Volunteers",
                newName: "PersonalData_Jmbg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PersonalData_Jmbg",
                table: "Volunteers",
                newName: "PersonalData_JMBG");
        }
    }
}
