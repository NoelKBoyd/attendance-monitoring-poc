using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Attendance.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDemoSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "app_user",
                columns: new[] { "user_id", "created_at", "display_name", "password_hash", "university_id" },
                values: new object[,]
                {
                    { 1L, new DateTime(2026, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Alice Student", "AQAAAAIAAYagAAAAEK/JrPqr12FFtDHxQ2mdkTU//jbxvl78oseBGD5FG7gQGI/R7jcr9Te3kSWLXLxbzg==", "S1000001" },
                    { 2L, new DateTime(2026, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Ben Student", "AQAAAAIAAYagAAAAEK/JrPqr12FFtDHxQ2mdkTU//jbxvl78oseBGD5FG7gQGI/R7jcr9Te3kSWLXLxbzg==", "S1000002" },
                    { 3L, new DateTime(2026, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Taylor Tutor", "AQAAAAIAAYagAAAAEK/JrPqr12FFtDHxQ2mdkTU//jbxvl78oseBGD5FG7gQGI/R7jcr9Te3kSWLXLxbzg==", "T2000001" }
                });

            migrationBuilder.InsertData(
                table: "module",
                columns: new[] { "module_id", "code", "title" },
                values: new object[] { 1L, "DEMO101", "Demonstration Module" });

            migrationBuilder.InsertData(
                table: "role",
                columns: new[] { "role_id", "name" },
                values: new object[,]
                {
                    { 1L, "Student" },
                    { 2L, "Tutor" }
                });

            migrationBuilder.InsertData(
                table: "room",
                columns: new[] { "room_id", "latitude", "longitude", "name", "radius_m" },
                values: new object[] { 1L, 53.3790m, -1.4660m, "Demo Room 1", 50 });

            migrationBuilder.InsertData(
                table: "module_occurrence",
                columns: new[] { "occurrence_id", "academic_year", "module_id", "semester" },
                values: new object[] { 1L, "2026/27", 1L, (short)1 });

            migrationBuilder.InsertData(
                table: "user_role",
                columns: new[] { "role_id", "user_id" },
                values: new object[,]
                {
                    { 1L, 1L },
                    { 1L, 2L },
                    { 2L, 3L }
                });

            migrationBuilder.InsertData(
                table: "enrolment",
                columns: new[] { "occurrence_id", "student_user_id" },
                values: new object[,]
                {
                    { 1L, 1L },
                    { 1L, 2L }
                });

            migrationBuilder.InsertData(
                table: "teaching_session",
                columns: new[] { "session_id", "ends_at", "finalised_at", "occurrence_id", "opened_at", "room_id", "session_type_id", "starts_at" },
                values: new object[,]
                {
                    { 1L, new DateTime(2026, 12, 1, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 1, 11, 0, 0, 0, DateTimeKind.Utc), 1L, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Utc), 1L, 3L, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Utc) },
                    { 2L, new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), null, 1L, new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Utc), 1L, 1L, new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3L, new DateTime(2027, 1, 12, 11, 0, 0, 0, DateTimeKind.Utc), null, 1L, null, 1L, 2L, new DateTime(2027, 1, 12, 9, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "attendance_record",
                columns: new[] { "record_id", "created_at", "session_id", "source_id", "status_id", "student_user_id", "updated_at" },
                values: new object[,]
                {
                    { 1001L, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Utc), 1L, 1L, 1L, 1L, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Utc) },
                    { 1002L, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Utc), 1L, 3L, 2L, 2L, new DateTime(2026, 12, 1, 11, 0, 0, 0, DateTimeKind.Utc) },
                    { 1003L, new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Utc), 2L, 3L, 6L, 1L, new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 1004L, new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Utc), 2L, 3L, 6L, 2L, new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "session_tutor",
                columns: new[] { "session_id", "user_id" },
                values: new object[,]
                {
                    { 1L, 3L },
                    { 2L, 3L },
                    { 3L, 3L }
                });

            migrationBuilder.InsertData(
                table: "attendance_history",
                columns: new[] { "history_id", "change_type_id", "changed_at", "changed_by_user_id", "explanation", "new_status_id", "previous_status_id", "reason_id", "record_id" },
                values: new object[,]
                {
                    { 1001L, 1L, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Utc), 1L, null, 1L, null, null, 1001L },
                    { 1002L, 3L, new DateTime(2026, 12, 1, 11, 0, 0, 0, DateTimeKind.Utc), null, null, 2L, 6L, null, 1002L }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "attendance_history",
                keyColumn: "history_id",
                keyValue: 1001L);

            migrationBuilder.DeleteData(
                table: "attendance_history",
                keyColumn: "history_id",
                keyValue: 1002L);

            migrationBuilder.DeleteData(
                table: "attendance_record",
                keyColumn: "record_id",
                keyValue: 1003L);

            migrationBuilder.DeleteData(
                table: "attendance_record",
                keyColumn: "record_id",
                keyValue: 1004L);

            migrationBuilder.DeleteData(
                table: "enrolment",
                keyColumns: new[] { "occurrence_id", "student_user_id" },
                keyValues: new object[] { 1L, 1L });

            migrationBuilder.DeleteData(
                table: "enrolment",
                keyColumns: new[] { "occurrence_id", "student_user_id" },
                keyValues: new object[] { 1L, 2L });

            migrationBuilder.DeleteData(
                table: "session_tutor",
                keyColumns: new[] { "session_id", "user_id" },
                keyValues: new object[] { 1L, 3L });

            migrationBuilder.DeleteData(
                table: "session_tutor",
                keyColumns: new[] { "session_id", "user_id" },
                keyValues: new object[] { 2L, 3L });

            migrationBuilder.DeleteData(
                table: "session_tutor",
                keyColumns: new[] { "session_id", "user_id" },
                keyValues: new object[] { 3L, 3L });

            migrationBuilder.DeleteData(
                table: "user_role",
                keyColumns: new[] { "role_id", "user_id" },
                keyValues: new object[] { 1L, 1L });

            migrationBuilder.DeleteData(
                table: "user_role",
                keyColumns: new[] { "role_id", "user_id" },
                keyValues: new object[] { 1L, 2L });

            migrationBuilder.DeleteData(
                table: "user_role",
                keyColumns: new[] { "role_id", "user_id" },
                keyValues: new object[] { 2L, 3L });

            migrationBuilder.DeleteData(
                table: "app_user",
                keyColumn: "user_id",
                keyValue: 3L);

            migrationBuilder.DeleteData(
                table: "attendance_record",
                keyColumn: "record_id",
                keyValue: 1001L);

            migrationBuilder.DeleteData(
                table: "attendance_record",
                keyColumn: "record_id",
                keyValue: 1002L);

            migrationBuilder.DeleteData(
                table: "role",
                keyColumn: "role_id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "role",
                keyColumn: "role_id",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "teaching_session",
                keyColumn: "session_id",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "teaching_session",
                keyColumn: "session_id",
                keyValue: 3L);

            migrationBuilder.DeleteData(
                table: "app_user",
                keyColumn: "user_id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "app_user",
                keyColumn: "user_id",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "teaching_session",
                keyColumn: "session_id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "module_occurrence",
                keyColumn: "occurrence_id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "room",
                keyColumn: "room_id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "module",
                keyColumn: "module_id",
                keyValue: 1L);
        }
    }
}
