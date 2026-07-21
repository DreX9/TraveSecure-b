using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TravelSecure.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIncidentEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Nota: se evita alterar la columna TransportCompany para no provocar cambios
            // potencialmente destructivos. Se mantiene la definición previa creada en
            // migraciones anteriores.

            migrationBuilder.CreateTable(
                name: "IncidentEntity",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncidentEntity", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IncidentEntity_CreatedAt",
                table: "IncidentEntity",
                column: "CreatedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IncidentEntity");
        }
    }
}
