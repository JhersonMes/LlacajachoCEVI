using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LlacajachoCEVI.Models
{
    public class Mesa
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MesaId { get; set; }
        public string Nombre { get; set; }   
        public string Estado { get; set; }   


        public ICollection<Pedido> Pedidos { get; set; }
    }
}
