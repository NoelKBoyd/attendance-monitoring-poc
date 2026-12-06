using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Attendance.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "app_user",
                columns: table => new
                {
                    user_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    university_id = table.Column<string>(type: "text", nullable: false),
                    display_name = table.Column<string>(type: "text", nullable: false),
                    password_hash = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_app_user", x => x.user_id);
                });

            migrationBuilder.CreateTable(
                name: "change_type",
                columns: table => new
                {
                    change_type_id = table.Column<long>(type: "bigint", nullable: false),
                    change_type = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_change_type", x => x.change_type_id);
                });

            migrationBuilder.CreateTable(
                name: "module",
                columns: table => new
                {
                    module_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_module", x => x.module_id);
                });

            migrationBuilder.CreateTable(
                name: "outcome",
                columns: table => new
                {
                    outcome_id = table.Column<long>(type: "bigint", nullable: false),
                    outcome = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_outcome", x => x.outcome_id);
                });

            migrationBuilder.CreateTable(
                name: "reason",
                columns: table => new
                {
                    reason_id = table.Column<long>(type: "bigint", nullable: false),
                    reason = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reason", x => x.reason_id);
                });

            migrationBuilder.CreateTable(
                name: "role",
                columns: table => new
                {
                    role_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_role", x => x.role_id);
                });

            migrationBuilder.CreateTable(
                name: "room",
                columns: table => new
                {
                    room_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false),
                    latitude = table.Column<decimal>(type: "numeric", nullable: false),
                    longitude = table.Column<decimal>(type: "numeric", nullable: false),
                    radius_m = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_room", x => x.room_id);
                });

            migrationBuilder.CreateTable(
                name: "session_type",
                columns: table => new
                {
                    session_type_id = table.Column<long>(type: "bigint", nullable: false),
                    session_type = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_session_type", x => x.session_type_id);
                });

            migrationBuilder.CreateTable(
                name: "source",
                columns: table => new
                {
                    source_id = table.Column<long>(type: "bigint", nullable: false),
                    source = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_source", x => x.source_id);
                });

            migrationBuilder.CreateTable(
                name: "status",
                columns: table => new
                {
                    status_id = table.Column<long>(type: "bigint", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_status", x => x.status_id);
                });

            migrationBuilder.CreateTable(
                name: "module_occurrence",
                columns: table => new
                {
                    occurrence_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    module_id = table.Column<long>(type: "bigint", nullable: false),
                    academic_year = table.Column<string>(type: "text", nullable: false),
                    semester = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_module_occurrence", x => x.occurrence_id);
                    table.ForeignKey(
                        name: "FK_module_occurrence_module_module_id",
                        column: x => x.module_id,
                        principalTable: "module",
                        principalColumn: "module_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "user_role",
                columns: table => new
                {
                    role_id = table.Column<long>(type: "bigint", nullable: false),
                    user_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_role", x => new { x.role_id, x.user_id });
                    table.ForeignKey(
                        name: "FK_user_role_app_user_user_id",
                        column: x => x.user_id,
                        principalTable: "app_user",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_user_role_role_role_id",
                        column: x => x.role_id,
                        principalTable: "role",
                        principalColumn: "role_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "enrolment",
                columns: table => new
                {
                    student_user_id = table.Column<long>(type: "bigint", nullable: false),
                    occurrence_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_enrolment", x => new { x.student_user_id, x.occurrence_id });
                    table.ForeignKey(
                        name: "FK_enrolment_app_user_student_user_id",
                        column: x => x.student_user_id,
                        principalTable: "app_user",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_enrolment_module_occurrence_occurrence_id",
                        column: x => x.occurrence_id,
                        principalTable: "module_occurrence",
                        principalColumn: "occurrence_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "teaching_session",
                columns: table => new
                {
                    session_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    occurrence_id = table.Column<long>(type: "bigint", nullable: false),
                    room_id = table.Column<long>(type: "bigint", nullable: false),
                    session_type_id = table.Column<long>(type: "bigint", nullable: false),
                    starts_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ends_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    opened_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    finalised_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_teaching_session", x => x.session_id);
                    table.ForeignKey(
                        name: "FK_teaching_session_module_occurrence_occurrence_id",
                        column: x => x.occurrence_id,
                        principalTable: "module_occurrence",
                        principalColumn: "occurrence_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_teaching_session_room_room_id",
                        column: x => x.room_id,
                        principalTable: "room",
                        principalColumn: "room_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_teaching_session_session_type_session_type_id",
                        column: x => x.session_type_id,
                        principalTable: "session_type",
                        principalColumn: "session_type_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "attendance_record",
                columns: table => new
                {
                    record_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    student_user_id = table.Column<long>(type: "bigint", nullable: false),
                    session_id = table.Column<long>(type: "bigint", nullable: false),
                    status_id = table.Column<long>(type: "bigint", nullable: false),
                    source_id = table.Column<long>(type: "bigint", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_attendance_record", x => x.record_id);
                    table.ForeignKey(
                        name: "FK_attendance_record_app_user_student_user_id",
                        column: x => x.student_user_id,
                        principalTable: "app_user",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_attendance_record_source_source_id",
                        column: x => x.source_id,
                        principalTable: "source",
                        principalColumn: "source_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_attendance_record_status_status_id",
                        column: x => x.status_id,
                        principalTable: "status",
                        principalColumn: "status_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_attendance_record_teaching_session_session_id",
                        column: x => x.session_id,
                        principalTable: "teaching_session",
                        principalColumn: "session_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "session_tutor",
                columns: table => new
                {
                    session_id = table.Column<long>(type: "bigint", nullable: false),
                    user_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_session_tutor", x => new { x.session_id, x.user_id });
                    table.ForeignKey(
                        name: "FK_session_tutor_app_user_user_id",
                        column: x => x.user_id,
                        principalTable: "app_user",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_session_tutor_teaching_session_session_id",
                        column: x => x.session_id,
                        principalTable: "teaching_session",
                        principalColumn: "session_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "attendance_history",
                columns: table => new
                {
                    history_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    record_id = table.Column<long>(type: "bigint", nullable: false),
                    change_type_id = table.Column<long>(type: "bigint", nullable: false),
                    previous_status_id = table.Column<long>(type: "bigint", nullable: true),
                    new_status_id = table.Column<long>(type: "bigint", nullable: false),
                    reason_id = table.Column<long>(type: "bigint", nullable: true),
                    explanation = table.Column<string>(type: "text", nullable: true),
                    changed_by_user_id = table.Column<long>(type: "bigint", nullable: true),
                    changed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_attendance_history", x => x.history_id);
                    table.ForeignKey(
                        name: "FK_attendance_history_app_user_changed_by_user_id",
                        column: x => x.changed_by_user_id,
                        principalTable: "app_user",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_attendance_history_attendance_record_record_id",
                        column: x => x.record_id,
                        principalTable: "attendance_record",
                        principalColumn: "record_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_attendance_history_change_type_change_type_id",
                        column: x => x.change_type_id,
                        principalTable: "change_type",
                        principalColumn: "change_type_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_attendance_history_reason_reason_id",
                        column: x => x.reason_id,
                        principalTable: "reason",
                        principalColumn: "reason_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_attendance_history_status_new_status_id",
                        column: x => x.new_status_id,
                        principalTable: "status",
                        principalColumn: "status_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_attendance_history_status_previous_status_id",
                        column: x => x.previous_status_id,
                        principalTable: "status",
                        principalColumn: "status_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "registration_attempt",
                columns: table => new
                {
                    attempt_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    record_id = table.Column<long>(type: "bigint", nullable: false),
                    attempt_no = table.Column<short>(type: "smallint", nullable: false),
                    outcome_id = table.Column<long>(type: "bigint", nullable: false),
                    distance_m = table.Column<int>(type: "integer", nullable: true),
                    attempted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_registration_attempt", x => x.attempt_id);
                    table.ForeignKey(
                        name: "FK_registration_attempt_attendance_record_record_id",
                        column: x => x.record_id,
                        principalTable: "attendance_record",
                        principalColumn: "record_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_registration_attempt_outcome_outcome_id",
                        column: x => x.outcome_id,
                        principalTable: "outcome",
                        principalColumn: "outcome_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "change_type",
                columns: new[] { "change_type_id", "change_type" },
                values: new object[,]
                {
                    { 1L, "Creation" },
                    { 2L, "Override" },
                    { 3L, "AutoAbsence" }
                });

            migrationBuilder.InsertData(
                table: "outcome",
                columns: new[] { "outcome_id", "outcome" },
                values: new object[,]
                {
                    { 1L, "InsideRadius" },
                    { 2L, "OutsideRadius" },
                    { 3L, "PermissionDenied" },
                    { 4L, "PositionUnavailable" }
                });

            migrationBuilder.InsertData(
                table: "reason",
                columns: new[] { "reason_id", "reason" },
                values: new object[,]
                {
                    { 1L, "RegistrationError" },
                    { 2L, "TechnicalProblem" },
                    { 3L, "LateArrival" },
                    { 4L, "AuthorisedAbsence" },
                    { 5L, "IncorrectClassOrStudentSelection" },
                    { 6L, "Other" }
                });

            migrationBuilder.InsertData(
                table: "session_type",
                columns: new[] { "session_type_id", "session_type" },
                values: new object[,]
                {
                    { 1L, "Lab" },
                    { 2L, "Seminar" },
                    { 3L, "Lecture" },
                    { 4L, "Other" }
                });

            migrationBuilder.InsertData(
                table: "source",
                columns: new[] { "source_id", "source" },
                values: new object[,]
                {
                    { 1L, "StudentRegistration" },
                    { 2L, "TutorOverride" },
                    { 3L, "SystemAutoAbsence" }
                });

            migrationBuilder.InsertData(
                table: "status",
                columns: new[] { "status_id", "status" },
                values: new object[,]
                {
                    { 1L, "Present" },
                    { 2L, "Absent" },
                    { 3L, "AuthorisedAbsence" },
                    { 4L, "LateArrival" },
                    { 5L, "LeftEarly" },
                    { 6L, "NotRecorded" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_app_user_university_id",
                table: "app_user",
                column: "university_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_attendance_history_change_type_id",
                table: "attendance_history",
                column: "change_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_attendance_history_changed_by_user_id",
                table: "attendance_history",
                column: "changed_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_attendance_history_new_status_id",
                table: "attendance_history",
                column: "new_status_id");

            migrationBuilder.CreateIndex(
                name: "IX_attendance_history_previous_status_id",
                table: "attendance_history",
                column: "previous_status_id");

            migrationBuilder.CreateIndex(
                name: "IX_attendance_history_reason_id",
                table: "attendance_history",
                column: "reason_id");

            migrationBuilder.CreateIndex(
                name: "IX_attendance_history_record_id",
                table: "attendance_history",
                column: "record_id");

            migrationBuilder.CreateIndex(
                name: "IX_attendance_record_session_id",
                table: "attendance_record",
                column: "session_id");

            migrationBuilder.CreateIndex(
                name: "IX_attendance_record_source_id",
                table: "attendance_record",
                column: "source_id");

            migrationBuilder.CreateIndex(
                name: "IX_attendance_record_status_id",
                table: "attendance_record",
                column: "status_id");

            migrationBuilder.CreateIndex(
                name: "IX_attendance_record_student_user_id",
                table: "attendance_record",
                column: "student_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_change_type_change_type",
                table: "change_type",
                column: "change_type",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_enrolment_occurrence_id",
                table: "enrolment",
                column: "occurrence_id");

            migrationBuilder.CreateIndex(
                name: "IX_module_code",
                table: "module",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_module_occurrence_module_id",
                table: "module_occurrence",
                column: "module_id");

            migrationBuilder.CreateIndex(
                name: "IX_outcome_outcome",
                table: "outcome",
                column: "outcome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_reason_reason",
                table: "reason",
                column: "reason",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_registration_attempt_outcome_id",
                table: "registration_attempt",
                column: "outcome_id");

            migrationBuilder.CreateIndex(
                name: "IX_registration_attempt_record_id",
                table: "registration_attempt",
                column: "record_id");

            migrationBuilder.CreateIndex(
                name: "IX_role_name",
                table: "role",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_room_name",
                table: "room",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_session_tutor_user_id",
                table: "session_tutor",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_session_type_session_type",
                table: "session_type",
                column: "session_type",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_source_source",
                table: "source",
                column: "source",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_status_status",
                table: "status",
                column: "status",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_teaching_session_occurrence_id",
                table: "teaching_session",
                column: "occurrence_id");

            migrationBuilder.CreateIndex(
                name: "IX_teaching_session_room_id",
                table: "teaching_session",
                column: "room_id");

            migrationBuilder.CreateIndex(
                name: "IX_teaching_session_session_type_id",
                table: "teaching_session",
                column: "session_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_user_role_user_id",
                table: "user_role",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "attendance_history");

            migrationBuilder.DropTable(
                name: "enrolment");

            migrationBuilder.DropTable(
                name: "registration_attempt");

            migrationBuilder.DropTable(
                name: "session_tutor");

            migrationBuilder.DropTable(
                name: "user_role");

            migrationBuilder.DropTable(
                name: "change_type");

            migrationBuilder.DropTable(
                name: "reason");

            migrationBuilder.DropTable(
                name: "attendance_record");

            migrationBuilder.DropTable(
                name: "outcome");

            migrationBuilder.DropTable(
                name: "role");

            migrationBuilder.DropTable(
                name: "app_user");

            migrationBuilder.DropTable(
                name: "source");

            migrationBuilder.DropTable(
                name: "status");

            migrationBuilder.DropTable(
                name: "teaching_session");

            migrationBuilder.DropTable(
                name: "module_occurrence");

            migrationBuilder.DropTable(
                name: "room");

            migrationBuilder.DropTable(
                name: "session_type");

            migrationBuilder.DropTable(
                name: "module");
        }
    }
}
