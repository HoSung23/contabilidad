using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp1.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixIngresosSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ComprobantePdf",
                schema: "Identity",
                table: "Ingreso",
                newName: "ComprobantePdfOriginal");

            migrationBuilder.AlterColumn<int>(
                name: "NumeroCuenta",
                schema: "Identity",
                table: "Ingreso",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "NumeroCheque",
                schema: "Identity",
                table: "Ingreso",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Boleta",
                schema: "Identity",
                table: "Ingreso",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmpresaRecibido",
                schema: "Identity",
                table: "Ingreso",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmpresaRecibido",
                schema: "Identity",
                table: "Ingreso");

            migrationBuilder.RenameColumn(
                name: "ComprobantePdfOriginal",
                schema: "Identity",
                table: "Ingreso",
                newName: "ComprobantePdf");

            migrationBuilder.AlterColumn<string>(
                name: "NumeroCuenta",
                schema: "Identity",
                table: "Ingreso",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NumeroCheque",
                schema: "Identity",
                table: "Ingreso",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Boleta",
                schema: "Identity",
                table: "Ingreso",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
