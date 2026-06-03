using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LlacajachoCEVI.Models
{
    public class Pedido
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PedidoId { get; set; }
        public DateTime FechaHora { get; set; }
        public string Estado { get; set; }
        
        public decimal Total { get; set; }


        public int MesaId { get; set; }
        public Mesa Mesa { get; set; }

        public int UsuarioId { get; set; }      
        public Usuario Usuario { get; set; }

        public int? ClienteId { get; set; }      
        public Cliente Cliente { get; set; }


        public ICollection<DetallePedido> DetallesPedido { get; set; }
        public ICollection<Pago> Pagos { get; set; }
    }
}
