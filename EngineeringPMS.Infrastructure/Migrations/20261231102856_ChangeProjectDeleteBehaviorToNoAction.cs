using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EngineeringPMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangeProjectDeleteBehaviorToNoAction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TimesheetEntries_Projects_ProjectId",
                table: "TimesheetEntries");

            migrationBuilder.AddForeignKey(
                name: "FK_TimesheetEntries_Projects_ProjectId",
                table: "TimesheetEntries",
                column: "ProjectId",
                principalTable: "Projects",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TimesheetEntries_Projects_ProjectId",
                table: "TimesheetEntries");

            migrationBuilder.AddForeignKey(
                name: "FK_TimesheetEntries_Projects_ProjectId",
                table: "TimesheetEntries",
                column: "ProjectId",
                principalTable: "Projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
