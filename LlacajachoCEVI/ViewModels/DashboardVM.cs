namespace LlacajachoCEVI.ViewModels
{
    public class DashboardVM
    {
        public string NombreUsuario { get; set; } 
        public string Rol { get; set; } 

        
        public int TotalPedidosHoy { get; set; }
        public int MesasOcupadas { get; set; }
        public int MesasLibres { get; set; }
        public decimal VentasHoy { get; set; }

        
        public int PedidosPendientes { get; set; }


        public decimal SaldoAperturaCaja { get; set; }
        public bool CajaAbierta { get; set; }

       
        public int PlacosListosParaServir { get; set; }
    }
}
