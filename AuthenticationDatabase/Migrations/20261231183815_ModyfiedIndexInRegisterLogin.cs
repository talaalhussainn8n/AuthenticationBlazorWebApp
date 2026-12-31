using Microsoft.EntityFrameworkCore.Migrations;
using System.CodeDom.Compiler;

#nullable disable

namespace AuthenticationDatabase.Migrations
{
    /// <inheritdoc />
    [GeneratedCode("dotnet ef migrations", "10.0.16")]
    public partial class ModyfiedIndexInRegisterLogin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RegisterLogin_Id_Benutzername",
                table: "RegisterLogin");

            migrationBuilder.CreateIndex(
                name: "IX_RegisterLogin_Benutzername",
                table: "RegisterLogin",
                column: "Benutzername",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegisterLogin_Id",
                table: "RegisterLogin",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RegisterLogin_Benutzername",
                table: "RegisterLogin");

            migrationBuilder.DropIndex(
                name: "IX_RegisterLogin_Id",
                table: "RegisterLogin");

            migrationBuilder.CreateIndex(
                name: "IX_RegisterLogin_Id_Benutzername",
                table: "RegisterLogin",
                columns: new[] { "Id", "Benutzername" },
                unique: true);
        }
    }
}
