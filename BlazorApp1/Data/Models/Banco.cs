namespace BlazorApp1.Data.Models
{
    public class Banco
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int NumeroCuenta { get; set; }
        public string Moneda { get; set; } = string.Empty;
        public string Empresa { get; set; } = string.Empty;
        public string BancoNombre { get; set; } = string.Empty;
    }
}
