using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Attendance.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UniqueRecordPerStudentAndSession : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_attendance_record_student_user_id",
                table: "attendance_record");

            migrationBuilder.CreateIndex(
                name: "IX_attendance_record_student_user_id_session_id",
                table: "attendance_record",
                columns: new[] { "student_user_id", "session_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_attendance_record_student_user_id_session_id",
                table: "attendance_record");

            migrationBuilder.CreateIndex(
                name: "IX_attendance_record_student_user_id",
                table: "attendance_record",
                column: "student_user_id");
        }
    }
}
