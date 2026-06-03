using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LlacajachoCEVI.Models
{
    public class Pago
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PagoId { get; set; }
        public string MetodoPago { get; set; }    
        public decimal MontoPagado { get; set; }
        public DateTime FechaPago { get; set; }

    
        public int PedidoId { get; set; }
        public Pedido Pedido { get; set; }

        public int? RolId { get; set; }    
    }
}
