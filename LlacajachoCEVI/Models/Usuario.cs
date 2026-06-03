using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LlacajachoCEVI.Models
{
    public class Usuario
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UsuarioId { get; set; }
        public string Nombre { get; set; }
        public string DNI { get; set; }
        public string Telefono { get; set; }
        public string Cargo { get; set; }
        public string PasswordHash { get; set; } 
        public bool Activo { get; set; }
        public string Correo {  get; set; }
        
        public int RolId { get; set; }
        public Rol Rol { get; set; }

        
        public ICollection<Pedido> Pedidos { get; set; }
    }
}
