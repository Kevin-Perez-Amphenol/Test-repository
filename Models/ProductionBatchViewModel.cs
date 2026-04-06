namespace TuProyectoMvc.Models
{
    public class ProductionBatchViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string TemplateId { get; set; } = string.Empty;
        public string TemplateName { get; set; } = string.Empty;
        public string Client { get; set; } = string.Empty;
        public string Line { get; set; } = string.Empty;
        public string BatchNumber { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string StartDate { get; set; } = string.Empty;
        public string Supervisor { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int Progress { get; set; }
        public string CurrentStation { get; set; } = string.Empty;
        public int Operators { get; set; }
        public int Completed { get; set; }
        public int Total { get; set; }
        public decimal Quality { get; set; }
    }
}
