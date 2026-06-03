using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LlacajachoCEVI.Models
{
    public class PlatilloInsumo
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PlatilloId { get; set; }
        public Platillo Platillo { get; set; }

        public int InsumoId { get; set; }
        public Insumo Insumo { get; set; }

        public decimal Cantidad { get; set; }   
    }
}
