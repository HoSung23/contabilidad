using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Data.Models
{
    [Table("SaldoEmpresa", Schema = "Identity")]
    public class SaldoEmpresa
    {
        public int Id { get; set; }

        [Required]
        public DateTime FechaRegistro { get; set; }

        [Required]
        public string TipoMovimiento { get; set; } = string.Empty; // "Ingreso" o "Egreso"

        [Required]
        public string Concepto { get; set; } = string.Empty;

        [Required]
        [Precision(18, 2)]
        public decimal Monto { get; set; }

        [Required]
        [Precision(18, 2)]
        public decimal SaldoResultante { get; set; }

        [Required]
        public string Usuario { get; set; } = string.Empty;
    }
}