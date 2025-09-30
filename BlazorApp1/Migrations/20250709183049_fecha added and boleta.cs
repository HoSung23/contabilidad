using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class fechaaddedandboleta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Boleta",
                schema: "Identity",
                table: "Ingreso",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaDeposito",
                schema: "Identity",
                table: "Ingreso",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Boleta",
                schema: "Identity",
                table: "Ingreso");

            migrationBuilder.DropColumn(
                name: "FechaDeposito",
                schema: "Identity",
                table: "Ingreso");
        }
    }
}
