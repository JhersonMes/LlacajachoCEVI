using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LlacajachoCEVI.Models
{
    public class Platillo
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PlatilloId { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public bool Estado { get; set; }   
        
        public int CategoriaId { get; set; }
        public Categoria Categoria { get; set; }

        public int ProveedorId { get; set; }
        public Proveedor Proveedor { get; set; }

        
        public ICollection<DetallePedido> DetallesPedido { get; set; }
        public ICollection<PlatilloInsumo> PlatilloInsumos { get; set; }  // tabla intermedia
    }
}
