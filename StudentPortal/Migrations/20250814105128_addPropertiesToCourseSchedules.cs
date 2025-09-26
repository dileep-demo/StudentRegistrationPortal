using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentMVC.Migrations
{
    /// <inheritdoc />
    public partial class addPropertiesToCourseSchedules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FromDate",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "FromTime",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "ToDate",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "ToTime",
                table: "Courses");

            migrationBuilder.RenameColumn(
                name: "Time",
                table: "CourseSchedules",
                newName: "ToTime");

            migrationBuilder.RenameColumn(
                name: "ScheduleDate",
                table: "CourseSchedules",
                newName: "ToDate");

            migrationBuilder.AddColumn<DateTime>(
                name: "FromDate",
                table: "CourseSchedules",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<TimeSpan>(
                name: "FromTime",
                table: "CourseSchedules",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FromDate",
                table: "CourseSchedules");

            migrationBuilder.DropColumn(
                name: "FromTime",
                table: "CourseSchedules");

            migrationBuilder.RenameColumn(
                name: "ToTime",
                table: "CourseSchedules",
                newName: "Time");

            migrationBuilder.RenameColumn(
                name: "ToDate",
                table: "CourseSchedules",
                newName: "ScheduleDate");

            migrationBuilder.AddColumn<DateTime>(
                name: "FromDate",
                table: "Courses",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "FromTime",
                table: "Courses",
                type: "time",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ToDate",
                table: "Courses",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "ToTime",
                table: "Courses",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));
        }
    }
}
