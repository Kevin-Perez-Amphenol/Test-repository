namespace TuProyectoMvc.Models
{
    public class RouteManagementViewModel
    {
        public UserSessionViewModel User { get; set; } = new();
        public string ViewMode { get; set; } = "templates";
        public string SearchTerm { get; set; } = string.Empty;
        public string FilterStatus { get; set; } = "all";
        public string FilterLine { get; set; } = "all";
        public string LastSync { get; set; } = string.Empty;
        public List<RouteTemplateViewModel> Templates { get; set; } = new();
        public List<ProductionBatchViewModel> Batches { get; set; } = new();
        public int TotalTemplates { get; set; }
        public int ActiveBatches { get; set; }
        public int PiecesInProcess { get; set; }
        public decimal AverageQuality { get; set; }
    }
}
