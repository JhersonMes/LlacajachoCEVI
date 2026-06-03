using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LlacajachoCEVI.Models
{
    public class Insumo
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int InsumoId { get; set; }
        public string Nombre { get; set; }
        public decimal StockActual { get; set; }
        public string UnidadMedida { get; set; }   

        // Navegación
        public ICollection<PlatilloInsumo> PlatilloInsumos { get; set; }
    }
}
