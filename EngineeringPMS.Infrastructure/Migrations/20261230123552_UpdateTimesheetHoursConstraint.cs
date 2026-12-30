using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EngineeringPMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTimesheetHoursConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_TimesheetEntries_HoursWorked_Positive",
                table: "TimesheetEntries");

            migrationBuilder.AddCheckConstraint(
                name: "CK_TimesheetEntries_HoursWorked_Range",
                table: "TimesheetEntries",
                sql: "[HoursWorked] > 0 AND [HoursWorked] <= 12");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_TimesheetEntries_HoursWorked_Range",
                table: "TimesheetEntries");

            migrationBuilder.AddCheckConstraint(
                name: "CK_TimesheetEntries_HoursWorked_Positive",
                table: "TimesheetEntries",
                sql: "[HoursWorked] > 0");
        }
    }
}
