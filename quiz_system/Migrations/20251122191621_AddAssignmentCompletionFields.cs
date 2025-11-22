using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace quiz_system.Migrations
{
    /// <inheritdoc />
    public partial class AddAssignmentCompletionFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DueAt",
                table: "ExamAssignments",
                newName: "DueDate");

            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedAt",
                table: "ExamAssignments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsCompleted",
                table: "ExamAssignments",
                type: "bit",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Enrollments",
                keyColumn: "ID",
                keyValue: 1,
                column: "EnrolledAt",
                value: new DateTime(2025, 11, 2, 21, 16, 19, 343, DateTimeKind.Local).AddTicks(5992));

            migrationBuilder.UpdateData(
                table: "Enrollments",
                keyColumn: "ID",
                keyValue: 2,
                column: "EnrolledAt",
                value: new DateTime(2025, 11, 4, 21, 16, 19, 343, DateTimeKind.Local).AddTicks(6095));

            migrationBuilder.UpdateData(
                table: "Enrollments",
                keyColumn: "ID",
                keyValue: 3,
                column: "EnrolledAt",
                value: new DateTime(2025, 11, 7, 21, 16, 19, 343, DateTimeKind.Local).AddTicks(6101));

            migrationBuilder.UpdateData(
                table: "Enrollments",
                keyColumn: "ID",
                keyValue: 4,
                column: "EnrolledAt",
                value: new DateTime(2025, 11, 12, 21, 16, 19, 343, DateTimeKind.Local).AddTicks(6105));

            migrationBuilder.UpdateData(
                table: "Enrollments",
                keyColumn: "ID",
                keyValue: 5,
                column: "EnrolledAt",
                value: new DateTime(2025, 11, 17, 21, 16, 19, 343, DateTimeKind.Local).AddTicks(6109));

            migrationBuilder.UpdateData(
                table: "ExamAssignments",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "AssignedAt", "CompletedAt", "IsCompleted" },
                values: new object[] { new DateTime(2025, 11, 19, 21, 16, 19, 343, DateTimeKind.Local).AddTicks(6531), null, null });

            migrationBuilder.UpdateData(
                table: "ExamAssignments",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "AssignedAt", "CompletedAt", "IsCompleted" },
                values: new object[] { new DateTime(2025, 11, 19, 21, 16, 19, 343, DateTimeKind.Local).AddTicks(6544), null, null });

            migrationBuilder.UpdateData(
                table: "ExamAssignments",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "AssignedAt", "CompletedAt", "IsCompleted" },
                values: new object[] { new DateTime(2025, 11, 19, 21, 16, 19, 343, DateTimeKind.Local).AddTicks(6549), null, null });

            migrationBuilder.UpdateData(
                table: "ExamAssignments",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "AssignedAt", "CompletedAt", "IsCompleted" },
                values: new object[] { new DateTime(2025, 11, 19, 21, 16, 19, 343, DateTimeKind.Local).AddTicks(6555), null, null });

            migrationBuilder.UpdateData(
                table: "ExamAssignments",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "AssignedAt", "CompletedAt", "IsCompleted" },
                values: new object[] { new DateTime(2025, 11, 19, 21, 16, 19, 343, DateTimeKind.Local).AddTicks(6560), null, null });

            migrationBuilder.UpdateData(
                table: "Results",
                keyColumn: "ID",
                keyValue: 1,
                column: "SubmittedAt",
                value: new DateTime(2025, 11, 21, 21, 16, 19, 343, DateTimeKind.Local).AddTicks(6721));

            migrationBuilder.UpdateData(
                table: "Results",
                keyColumn: "ID",
                keyValue: 2,
                column: "SubmittedAt",
                value: new DateTime(2025, 11, 21, 21, 16, 19, 343, DateTimeKind.Local).AddTicks(6730));

            migrationBuilder.UpdateData(
                table: "Results",
                keyColumn: "ID",
                keyValue: 3,
                column: "SubmittedAt",
                value: new DateTime(2025, 11, 21, 21, 16, 19, 343, DateTimeKind.Local).AddTicks(6736));

            migrationBuilder.UpdateData(
                table: "Results",
                keyColumn: "ID",
                keyValue: 4,
                column: "SubmittedAt",
                value: new DateTime(2025, 11, 21, 21, 16, 19, 343, DateTimeKind.Local).AddTicks(6740));

            migrationBuilder.UpdateData(
                table: "Results",
                keyColumn: "ID",
                keyValue: 5,
                column: "SubmittedAt",
                value: new DateTime(2025, 11, 21, 21, 16, 19, 343, DateTimeKind.Local).AddTicks(6745));

            migrationBuilder.UpdateData(
                table: "StudentAnswers",
                keyColumn: "ID",
                keyValue: 1,
                column: "AnsweredAt",
                value: new DateTime(2025, 11, 20, 21, 16, 19, 343, DateTimeKind.Local).AddTicks(6632));

            migrationBuilder.UpdateData(
                table: "StudentAnswers",
                keyColumn: "ID",
                keyValue: 2,
                column: "AnsweredAt",
                value: new DateTime(2025, 11, 20, 21, 16, 19, 343, DateTimeKind.Local).AddTicks(6642));

            migrationBuilder.UpdateData(
                table: "StudentAnswers",
                keyColumn: "ID",
                keyValue: 3,
                column: "AnsweredAt",
                value: new DateTime(2025, 11, 20, 21, 16, 19, 343, DateTimeKind.Local).AddTicks(6647));

            migrationBuilder.UpdateData(
                table: "StudentAnswers",
                keyColumn: "ID",
                keyValue: 4,
                column: "AnsweredAt",
                value: new DateTime(2025, 11, 20, 21, 16, 19, 343, DateTimeKind.Local).AddTicks(6656));

            migrationBuilder.UpdateData(
                table: "StudentAnswers",
                keyColumn: "ID",
                keyValue: 5,
                column: "AnsweredAt",
                value: new DateTime(2025, 11, 20, 21, 16, 19, 343, DateTimeKind.Local).AddTicks(6662));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompletedAt",
                table: "ExamAssignments");

            migrationBuilder.DropColumn(
                name: "IsCompleted",
                table: "ExamAssignments");

            migrationBuilder.RenameColumn(
                name: "DueDate",
                table: "ExamAssignments",
                newName: "DueAt");

            migrationBuilder.UpdateData(
                table: "Enrollments",
                keyColumn: "ID",
                keyValue: 1,
                column: "EnrolledAt",
                value: new DateTime(2025, 10, 18, 23, 30, 28, 301, DateTimeKind.Local).AddTicks(3902));

            migrationBuilder.UpdateData(
                table: "Enrollments",
                keyColumn: "ID",
                keyValue: 2,
                column: "EnrolledAt",
                value: new DateTime(2025, 10, 20, 23, 30, 28, 301, DateTimeKind.Local).AddTicks(4024));

            migrationBuilder.UpdateData(
                table: "Enrollments",
                keyColumn: "ID",
                keyValue: 3,
                column: "EnrolledAt",
                value: new DateTime(2025, 10, 23, 23, 30, 28, 301, DateTimeKind.Local).AddTicks(4033));

            migrationBuilder.UpdateData(
                table: "Enrollments",
                keyColumn: "ID",
                keyValue: 4,
                column: "EnrolledAt",
                value: new DateTime(2025, 10, 28, 23, 30, 28, 301, DateTimeKind.Local).AddTicks(4041));

            migrationBuilder.UpdateData(
                table: "Enrollments",
                keyColumn: "ID",
                keyValue: 5,
                column: "EnrolledAt",
                value: new DateTime(2025, 11, 2, 23, 30, 28, 301, DateTimeKind.Local).AddTicks(4050));

            migrationBuilder.UpdateData(
                table: "ExamAssignments",
                keyColumn: "ID",
                keyValue: 1,
                column: "AssignedAt",
                value: new DateTime(2025, 11, 4, 23, 30, 28, 301, DateTimeKind.Local).AddTicks(4894));

            migrationBuilder.UpdateData(
                table: "ExamAssignments",
                keyColumn: "ID",
                keyValue: 2,
                column: "AssignedAt",
                value: new DateTime(2025, 11, 4, 23, 30, 28, 301, DateTimeKind.Local).AddTicks(4928));

            migrationBuilder.UpdateData(
                table: "ExamAssignments",
                keyColumn: "ID",
                keyValue: 3,
                column: "AssignedAt",
                value: new DateTime(2025, 11, 4, 23, 30, 28, 301, DateTimeKind.Local).AddTicks(4935));

            migrationBuilder.UpdateData(
                table: "ExamAssignments",
                keyColumn: "ID",
                keyValue: 4,
                column: "AssignedAt",
                value: new DateTime(2025, 11, 4, 23, 30, 28, 301, DateTimeKind.Local).AddTicks(4944));

            migrationBuilder.UpdateData(
                table: "ExamAssignments",
                keyColumn: "ID",
                keyValue: 5,
                column: "AssignedAt",
                value: new DateTime(2025, 11, 4, 23, 30, 28, 301, DateTimeKind.Local).AddTicks(4950));

            migrationBuilder.UpdateData(
                table: "Results",
                keyColumn: "ID",
                keyValue: 1,
                column: "SubmittedAt",
                value: new DateTime(2025, 11, 6, 23, 30, 28, 301, DateTimeKind.Local).AddTicks(5270));

            migrationBuilder.UpdateData(
                table: "Results",
                keyColumn: "ID",
                keyValue: 2,
                column: "SubmittedAt",
                value: new DateTime(2025, 11, 6, 23, 30, 28, 301, DateTimeKind.Local).AddTicks(5288));

            migrationBuilder.UpdateData(
                table: "Results",
                keyColumn: "ID",
                keyValue: 3,
                column: "SubmittedAt",
                value: new DateTime(2025, 11, 6, 23, 30, 28, 301, DateTimeKind.Local).AddTicks(5296));

            migrationBuilder.UpdateData(
                table: "Results",
                keyColumn: "ID",
                keyValue: 4,
                column: "SubmittedAt",
                value: new DateTime(2025, 11, 6, 23, 30, 28, 301, DateTimeKind.Local).AddTicks(5304));

            migrationBuilder.UpdateData(
                table: "Results",
                keyColumn: "ID",
                keyValue: 5,
                column: "SubmittedAt",
                value: new DateTime(2025, 11, 6, 23, 30, 28, 301, DateTimeKind.Local).AddTicks(5310));

            migrationBuilder.UpdateData(
                table: "StudentAnswers",
                keyColumn: "ID",
                keyValue: 1,
                column: "AnsweredAt",
                value: new DateTime(2025, 11, 5, 23, 30, 28, 301, DateTimeKind.Local).AddTicks(5091));

            migrationBuilder.UpdateData(
                table: "StudentAnswers",
                keyColumn: "ID",
                keyValue: 2,
                column: "AnsweredAt",
                value: new DateTime(2025, 11, 5, 23, 30, 28, 301, DateTimeKind.Local).AddTicks(5113));

            migrationBuilder.UpdateData(
                table: "StudentAnswers",
                keyColumn: "ID",
                keyValue: 3,
                column: "AnsweredAt",
                value: new DateTime(2025, 11, 5, 23, 30, 28, 301, DateTimeKind.Local).AddTicks(5122));

            migrationBuilder.UpdateData(
                table: "StudentAnswers",
                keyColumn: "ID",
                keyValue: 4,
                column: "AnsweredAt",
                value: new DateTime(2025, 11, 5, 23, 30, 28, 301, DateTimeKind.Local).AddTicks(5132));

            migrationBuilder.UpdateData(
                table: "StudentAnswers",
                keyColumn: "ID",
                keyValue: 5,
                column: "AnsweredAt",
                value: new DateTime(2025, 11, 5, 23, 30, 28, 301, DateTimeKind.Local).AddTicks(5139));
        }
    }
}
