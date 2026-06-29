using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TravelSecure.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDniLicenseAndTransportCompanyToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Añadir columnas nuevas. Para evitar errores en tablas existentes, DNI se añade con valor por defecto vacío.
            migrationBuilder.AddColumn<string>(
                name: "Dni",
                table: "UserEntity",
                type: "nvarchar(8)",
                maxLength: 8,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "License",
                table: "UserEntity",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransportCompany",
                table: "UserEntity",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            // Copiar Lastname dentro de Name para mantener datos antes de eliminar la columna Lastname.
            migrationBuilder.Sql("UPDATE UserEntity SET Name = LTRIM(RTRIM(CONCAT(Name, ' ', Lastname)));" );

            // Eliminar columna Lastname (ya no se usa en el modelo)
            migrationBuilder.DropColumn(
                name: "Lastname",
                table: "UserEntity");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Restaurar Lastname como columna vacía para reversión (no se puede recuperar el valor original con seguridad)
            migrationBuilder.AddColumn<string>(
                name: "Lastname",
                table: "UserEntity",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            // Opcional: intentar separar Name en Name y Lastname no es fiable, así que dejamos Lastname vacío.

            migrationBuilder.DropColumn(
                name: "Dni",
                table: "UserEntity");

            migrationBuilder.DropColumn(
                name: "License",
                table: "UserEntity");

            migrationBuilder.DropColumn(
                name: "TransportCompany",
                table: "UserEntity");
        }
    }
}
