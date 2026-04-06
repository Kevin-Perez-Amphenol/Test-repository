namespace TuProyectoMvc.Models
{
    public class RouteTemplateViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string PartNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Client { get; set; } = string.Empty;
        public string Revision { get; set; } = string.Empty;
        public int Stations { get; set; }
        public List<string> Processes { get; set; } = new();
        public string EstimatedTime { get; set; } = string.Empty;
        public string LastUsed { get; set; } = string.Empty;
        public int TotalBatches { get; set; }
        public decimal AvgQuality { get; set; }
        public string SyncStatus { get; set; } = string.Empty;
        public string LastSync { get; set; } = string.Empty;
        public string SourceSystem { get; set; } = string.Empty;
        public string DocumentType { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
    }
}
