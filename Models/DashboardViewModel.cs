namespace TuProyectoMvc.Models
{
    public class DashboardViewModel
    {
        public UserSessionViewModel User { get; set; } = new();
        public List<MetricCardViewModel> Metrics { get; set; } = new();
        public List<QuickAccessViewModel> QuickAccessModules { get; set; } = new();
        public List<RouteCardViewModel> Routes { get; set; } = new();
        public List<ProductionLineViewModel> ProductionLines { get; set; } = new();
    }
}
