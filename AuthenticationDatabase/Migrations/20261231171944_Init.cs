using Microsoft.EntityFrameworkCore.Migrations;
using System.CodeDom.Compiler;

#nullable disable

namespace AuthenticationDatabase.Migrations
{
    /// <inheritdoc />
    [GeneratedCode("dotnet ef migrations add Init", "10.0.16")]
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RegisterLogin",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Benutzername = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Passwort = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Concurrency = table.Column<byte[]>(type: "bytea", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegisterLogin", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RegisterLogin_Id_Benutzername",
                table: "RegisterLogin",
                columns: new[] { "Id", "Benutzername" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RegisterLogin");
        }
    }
}
