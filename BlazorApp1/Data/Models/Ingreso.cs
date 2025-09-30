using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Data.Models
{
    [Table("Ingreso", Schema = "Identity")]
    public class Ingreso
    {
        public int Id { get; set; }

        // Datos generales
        [Required]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
        [Required]
        public string Recibido { get; set; } = "";
        [Required]
        public string Nombre { get; set; } = "";
        [Required]
        public string Concepto { get; set; } = "";
        [Required]
        public decimal Valor { get; set; } = 0;

        // Comprobante PDF - cambiamos el nombre de la columna
        [Column("ComprobantePdfOriginal")]
        public byte[]? ComprobantePdf { get; set; }

        // Cheque
        public DateTime? FechaCheque { get; set; }
        public string? Banco { get; set; }
        public int? NumeroCuenta { get; set; }
        public int? NumeroCheque { get; set; }
        public int? Boleta { get; set; }

        // Depósito/Efectivo
        public DateTime? FechaDeposito { get; set; }
        public string? EmpresaRecibido { get; set; }

        // Confirmaciones de administradores
        public bool ConfirmadoAdmin1 { get; set; }
        public bool ConfirmadoAdmin2 { get; set; }

        // Add this property to fix the error
        [Required]
        public string TipoIngreso { get; set; } = "";
    }
}