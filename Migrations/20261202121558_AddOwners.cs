using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeFitAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddOwners : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            BeFit.Data.DemoOwners.Up(migrationBuilder);
            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "Sessions",
                type: "TEXT",
                nullable: true);

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "5d1f3a52-0b0e-4b8f-9a63-0f5d0c4a7e21", "a3c1d6e8-7b2f-4c9d-8e1a-2f6b5c4d3e10", "Administrator", "ADMINISTRATOR" });

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_CreatedById",
                table: "Sessions",
                column: "CreatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Sessions_AspNetUsers_CreatedById",
                table: "Sessions",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            BeFit.Data.DemoOwners.Down(migrationBuilder);
            migrationBuilder.DropForeignKey(
                name: "FK_Sessions_AspNetUsers_CreatedById",
                table: "Sessions");

            migrationBuilder.DropIndex(
                name: "IX_Sessions_CreatedById",
                table: "Sessions");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5d1f3a52-0b0e-4b8f-9a63-0f5d0c4a7e21");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "Sessions");
        }
    }
}
