using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class notificationsaded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "ComprobantePdf",
                schema: "Identity",
                table: "Ingreso",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Egreso",
                schema: "Identity",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Recibido = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TipoEgreso = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Concepto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Destinatario = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaCheque = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Banco = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumeroCuenta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumeroCheque = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConfirmadoAdmin1 = table.Column<bool>(type: "bit", nullable: false),
                    ConfirmadoAdmin2 = table.Column<bool>(type: "bit", nullable: false),
                    ComprobantePdf = table.Column<byte[]>(type: "varbinary(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Egreso", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Notificacion",
                schema: "Identity",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mensaje = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RemitenteId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notificacion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SaldoEmpresa",
                schema: "Identity",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TipoMovimiento = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Concepto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Monto = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SaldoResultante = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Usuario = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaldoEmpresa", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NotificacionUsuario",
                schema: "Identity",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NotificacionId = table.Column<int>(type: "int", nullable: false),
                    UsuarioId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Visto = table.Column<bool>(type: "bit", nullable: false),
                    FechaVisto = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotificacionUsuario", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NotificacionUsuario_Notificacion_NotificacionId",
                        column: x => x.NotificacionId,
                        principalSchema: "Identity",
                        principalTable: "Notificacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_NotificacionUsuario_NotificacionId",
                schema: "Identity",
                table: "NotificacionUsuario",
                column: "NotificacionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Egreso",
                schema: "Identity");

            migrationBuilder.DropTable(
                name: "NotificacionUsuario",
                schema: "Identity");

            migrationBuilder.DropTable(
                name: "SaldoEmpresa",
                schema: "Identity");

            migrationBuilder.DropTable(
                name: "Notificacion",
                schema: "Identity");

            migrationBuilder.DropColumn(
                name: "ComprobantePdf",
                schema: "Identity",
                table: "Ingreso");
        }
    }
}
