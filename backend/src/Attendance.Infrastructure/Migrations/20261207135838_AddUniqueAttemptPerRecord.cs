using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Attendance.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueAttemptPerRecord : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_registration_attempt_record_id",
                table: "registration_attempt");

            migrationBuilder.CreateIndex(
                name: "IX_registration_attempt_record_id_attempt_no",
                table: "registration_attempt",
                columns: new[] { "record_id", "attempt_no" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_registration_attempt_record_id_attempt_no",
                table: "registration_attempt");

            migrationBuilder.CreateIndex(
                name: "IX_registration_attempt_record_id",
                table: "registration_attempt",
                column: "record_id");
        }
    }
}
