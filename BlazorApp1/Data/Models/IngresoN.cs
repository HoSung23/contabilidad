using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Data.Models
{
    [Table("IngresoN", Schema = "Identity")]
    public class IngresoN
    {
        [Key]
        public int Id { get; set; }

        // ----- CAMPOS COMUNES -----
        [Required]
        public DateTime FechaRegistro { get; set; }

        [Required, MaxLength(100)]
        public string Usuario { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string Cliente { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Concepto { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? NumeroFactura { get; set; }

        [MaxLength(50)]
        public string EstadoIngreso { get; set; } = "Pendiente";

        public DateTime? FechaDeposito { get; set; }

        [MaxLength(50)]
        public string? NumeroCuenta { get; set; }

        // ----- EFECTIVO / DEPÓSITO -----
        public DateTime? FechaRecibido { get; set; }

        [Precision(18, 2)]
        public decimal? MontoEfectivo { get; set; }

        [MaxLength(100)]
        public string? BancoEfectivo { get; set; }

        [Precision(18, 2)]
        public decimal? MontoDepositoEfectivo { get; set; }

        [MaxLength(50)]
        public string? NumeroBoletaEfectivo { get; set; }

        [MaxLength(150)]
        public string? EmpresaQueRecibioDinero { get; set; }

        public byte[]? BoletaDepositoPdf { get; set; }
        public byte[]? FacturaPdfEfectivo { get; set; }
        public byte[]? RetencionIsrPdfEfectivo { get; set; }

        // ----- TRANSFERENCIA -----
        [MaxLength(100)]
        public string? BancoTransferencia { get; set; }

        [Precision(18, 2)]
        public decimal? MontoDepositoTransferencia { get; set; }

        [MaxLength(150)]
        public string? EmpresaQueRecibioDineroTransferencia { get; set; }

        public byte[]? BoletaTransferenciaPdf { get; set; }
        public byte[]? FacturaPdfTransferencia { get; set; }
        public byte[]? RetencionIsrPdfTransferencia { get; set; }

        // ----- CHEQUE -----
        [MaxLength(100)]
        public string? BancoCheque { get; set; }

        [MaxLength(50)]
        public string? NumeroCheque { get; set; }

        [MaxLength(150)]
        public string? NombreBeneficiarioCheque { get; set; }

        [Precision(18, 2)]
        public decimal? MontoCheque { get; set; }

        public DateTime? FechaDepositoCheque { get; set; }

        [MaxLength(100)]
        public string? BancoDepositoCheque { get; set; }

        [MaxLength(50)]
        public string? NumeroCuentaDepositoCheque { get; set; }

        [MaxLength(50)]
        public string? NumeroBoletaDepositoCheque { get; set; }

        [MaxLength(150)]
        public string? NombreDepositadoCheque { get; set; }

        public byte[]? FotoCheque { get; set; }
        public byte[]? BoletaDepositoCheque { get; set; }
        public byte[]? FacturaPdfCheque { get; set; }
        public byte[]? RetencionIsrPdfCheque { get; set; }
    }
}