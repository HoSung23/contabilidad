using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Data.Models
{
    [Table("NotificacionUsuario", Schema = "Identity")]
    public class NotificacionUsuario
    {
        public int Id { get; set; }
        [Required]
        public int NotificacionId { get; set; }
        [Required]
        public string UsuarioId { get; set; } = string.Empty;
        public bool Visto { get; set; } = false;
        public DateTime? FechaVisto { get; set; }

        [ForeignKey("NotificacionId")]
        public virtual Notificacion? Notificacion { get; set; }
    }
}