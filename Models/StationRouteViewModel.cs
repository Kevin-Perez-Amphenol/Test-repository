namespace TuProyectoMvc.Models
{
    public class StationRouteViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string PartNumber { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Client { get; set; } = string.Empty;
        public string Revision { get; set; } = string.Empty;
        public string Industry { get; set; } = string.Empty;
        public string ControlPlan { get; set; } = string.Empty;
        public decimal QualityToday { get; set; }
        public int OutputToday { get; set; }
        public int Alerts { get; set; }
        public List<StationProcessViewModel> Processes { get; set; } = new();
    }
}
