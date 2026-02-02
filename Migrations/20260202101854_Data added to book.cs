using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Backend_api.Migrations
{
    /// <inheritdoc />
    public partial class Dataaddedtobook : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "book",
                columns: new[] { "id", "Author", "Desc", "Title" },
                values: new object[,]
                {
                    { 1, "Arjun Rao", "A deep dive into how compilers think, fail, and quietly save developers from themselves.", "The Silent Compiler" },
                    { 2, "Meera Iyer", "An intuitive guide to asynchronous programming without drowning in threads and callbacks.", "Async Await Explained Like You're Human" },
                    { 3, "Daniel West", "Designing APIs that age well, avoid breaking changes, and keep frontend developers sane.", "REST Without Regret" },
                    { 4, "Kunal Verma", "Understanding state management across modern UI frameworks with practical examples.", "The State of State" },
                    { 5, "Sarah Mitchell", "How clean architecture survives deadlines, legacy systems, and real-world constraints.", "Clean Code, Messy Reality" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "book",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "book",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "book",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "book",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "book",
                keyColumn: "id",
                keyValue: 5);
        }
    }
}
