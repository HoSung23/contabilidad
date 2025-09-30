using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Data.Models
{
    [Table("Notificacion", Schema = "Identity")]
    public class Notificacion
    {
        public int Id { get; set; }
        [Required]
        public string Titulo { get; set; } = string.Empty;
        [Required]
        public string Mensaje { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public string? RemitenteId { get; set; }
        public virtual ICollection<NotificacionUsuario> Usuarios { get; set; } = new List<NotificacionUsuario>();
    }
}