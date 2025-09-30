using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Data.Models
{
    [Table("ReporteDiarioModel", Schema = "Identity")]
    public class ReporteDiarioModel
    {
        public int id { get; set; }
        public DateTime? fecha { get; set; }
        public string? nombre { get; set; }
        public string? Estado { get; set; }
    }
}
