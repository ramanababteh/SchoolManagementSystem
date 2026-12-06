using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class RemoveEnrollmentIsApproved : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "Enrollments");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Enrollments_Approval",
                table: "Enrollments",
                sql: "([ApprovedByEmployeeId] IS NULL AND [ApprovedAt] IS NULL) OR ([ApprovedByEmployeeId] IS NOT NULL AND [ApprovedAt] IS NOT NULL)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Enrollments_Approval",
                table: "Enrollments");

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "Enrollments",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
