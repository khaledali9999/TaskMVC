using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaskMVC.Migrations
{
    /// <inheritdoc />
    public partial class UpdateModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "Id", "ImageUrl", "Name", "Specialization" },
                values: new object[,]
                {
                    { 1, "/images/doctor1.jpg", "Dr. Ahmed Ali", "Cardiology" },
                    { 2, "/images/doctor2.jpg", "Dr. Mona Hassan", "Dermatology" },
                    { 3, "/images/doctor3.jpg", "Dr. Karim Samir", "Neurology" },
                    { 4, "/images/doctor4.jpg", "Dr. Sarah Magdy", "Pediatrics" },
                    { 5, "/images/doctor5.jpg", "Dr. Omar Tarek", "Orthopedics" },
                    { 6, "/images/doctor6.jpg", "Dr. Laila Hany", "Ophthalmology" },
                    { 7, "/images/doctor1.jpg", "Dr. Youssef Nabil", "ENT" },
                    { 8, "/images/doctor2.jpg", "Dr. Huda Fathi", "Psychiatry" },
                    { 9, "/images/doctor3.jpg", "Dr. Khaled Mohamed", "Urology" },
                    { 10, "/images/doctor4.jpg", "Dr. Rana Adel", "Dentistry" },
                    { 11, "/images/doctor5.jpg", "Dr. Samir Lotfy", "Gastroenterology" },
                    { 12, "/images/doctor6.jpg", "Dr. Mariam Fouad", "Gynecology" },
                    { 13, "/images/doctor1.jpg", "Dr. Ibrahim Hassan", "Oncology" },
                    { 14, "/images/doctor2.jpg", "Dr. Farida Gamal", "Rheumatology" },
                    { 15, "/images/doctor3.jpg", "Dr. Mostafa Adel", "Pulmonology" },
                    { 16, "/images/doctor4.jpg", "Dr. Nourhan Essam", "Family Medicine" },
                    { 17, "/images/doctor5.jpg", "Dr. Walid Saad", "General Surgery" },
                    { 18, "/images/doctor6.jpg", "Dr. Dalia Hossam", "Endocrinology" },
                    { 19, "/images/doctor1.jpg", "Dr. Tamer Khalil", "Plastic Surgery" },
                    { 20, "/images/doctor2.jpg", "Dr. Salma Ehab", "Radiology" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 20);
        }
    }
}
