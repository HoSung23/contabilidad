namespace BlazorApp1.Data.Models
{
    public class IngresoEfectivo
    {
        public int Id { get; set; }
        public DateTime? Fecha { get; set; }
        public string? TipoIngreso { get; set; } // Efectivo, Transferencia, Cheque, etc.
        public string? Cliente { get; set; } // Nombre del cliente o entidad que realiza el ingreso
        public string? Descripcion { get; set; }
        public int? Factura { get; set; } // Número de factura o comprobante asociado al ingreso
        public decimal Monto { get; set; }
        public string Solicitante { get; set; } // Nombre de la persona que solicita el ingreso
        public int? NumeroDoc { get; set; } //Numero del documento
        public string? TipoMovimiento { get; set; } // Tipo de movimiento (Ingreso, Egreso)
        public string? Comentarios { get; set; }
        public string? UsuarioCreacion { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
