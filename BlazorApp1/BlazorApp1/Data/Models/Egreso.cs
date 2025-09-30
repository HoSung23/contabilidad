using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Data.Models
{
    [Table("Egreso", Schema = "Identity")]
    public class Egreso
    {
        public int Id { get; set; }

        [Required]
        public DateTime FechaRegistro { get; set; }

        [Required]
        public string Recibido { get; set; } = string.Empty;

        [Required]
        public string TipoEgreso { get; set; } = string.Empty; // Efectivo, Cheque, Transferencia, etc.

        [Required]
        public string Concepto { get; set; } = string.Empty;

        [Required]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [Precision(18, 2)]
        public decimal Valor { get; set; }

        [Required]
        public string Destinatario { get; set; } = string.Empty;

        public DateTime? FechaCheque { get; set; }
        public string? Banco { get; set; }
        public string? NumeroCuenta { get; set; }
        public string? NumeroCheque { get; set; }

        public bool ConfirmadoAdmin1 { get; set; }
        public bool ConfirmadoAdmin2 { get; set; }

        public byte[]? ComprobantePdf { get; set; }
    }
}