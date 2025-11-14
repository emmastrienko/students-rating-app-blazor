using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentRatingBlazor.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "StudentId", "Address", "BirthDate", "FirstName", "LastName", "MiddleName", "Phone" },
                values: new object[,]
                {
                    { 1, "Kyiv", new DateTime(2000, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Petro", "Ivanenko", null, "123-456-7890" },
                    { 2, "Lviv", new DateTime(2001, 3, 20, 0, 0, 0, 0, DateTimeKind.Utc), "Maria", "Kovalenko", null, "098-765-4321" },
                    { 3, "Odesa", new DateTime(2002, 7, 10, 0, 0, 0, 0, DateTimeKind.Utc), "Anna", "Bondar", null, "111-222-3333" },
                    { 4, "Kharkiv", new DateTime(1999, 11, 5, 0, 0, 0, 0, DateTimeKind.Utc), "Dmytro", "Tkachenko", null, "444-555-6666" },
                    { 5, "Dnipro", new DateTime(2000, 9, 25, 0, 0, 0, 0, DateTimeKind.Utc), "Kateryna", "Melnyk", null, "777-888-9999" }
                });

            migrationBuilder.InsertData(
                table: "Teachers",
                columns: new[] { "TeacherId", "FirstName", "LastName", "MiddleName" },
                values: new object[,]
                {
                    { 1, "Ivan", "Petrenko", null },
                    { 2, "Olena", "Sydorenko", null }
                });

            migrationBuilder.InsertData(
                table: "Subjects",
                columns: new[] { "SubjectId", "MaxRating", "SubjectName", "TeacherId" },
                values: new object[,]
                {
                    { 1, 100, "Mathematics", 1 },
                    { 2, 100, "Programming", 1 },
                    { 3, 100, "English Language", 2 },
                    { 4, 100, "History", 2 }
                });

            migrationBuilder.InsertData(
                table: "Ratings",
                columns: new[] { "RatingId", "RatingMonth", "RatingValue", "StudentId", "SubjectId" },
                values: new object[,]
                {
                    { 1, "November", 85, 1, 1 },
                    { 2, "November", 90, 1, 2 },
                    { 3, "November", 70, 2, 1 },
                    { 4, "November", 88, 2, 4 },
                    { 5, "November", 60, 3, 1 },
                    { 6, "November", 87, 3, 3 },
                    { 7, "November", 80, 4, 3 },
                    { 8, "November", 78, 4, 2 },
                    { 9, "November", 77, 5, 2 },
                    { 10, "November", 90, 5, 3 },
                    { 11, "October", 50, 1, 1 },
                    { 12, "October", 100, 2, 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Ratings",
                keyColumn: "RatingId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Ratings",
                keyColumn: "RatingId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Ratings",
                keyColumn: "RatingId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Ratings",
                keyColumn: "RatingId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Ratings",
                keyColumn: "RatingId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Ratings",
                keyColumn: "RatingId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Ratings",
                keyColumn: "RatingId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Ratings",
                keyColumn: "RatingId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Ratings",
                keyColumn: "RatingId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Ratings",
                keyColumn: "RatingId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Ratings",
                keyColumn: "RatingId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Ratings",
                keyColumn: "RatingId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StudentId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StudentId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StudentId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StudentId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StudentId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "SubjectId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "SubjectId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "SubjectId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "SubjectId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "TeacherId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Teachers",
                keyColumn: "TeacherId",
                keyValue: 2);
        }
    }
}
