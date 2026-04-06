namespace TuProyectoMvc.Models
{
    public class SupervisorDocumentViewModel
    {
        public string ItemNumber { get; set; } = string.Empty;
        public string ProductDescription { get; set; } = string.Empty;
        public string Revision { get; set; } = string.Empty;
        public string Client { get; set; } = string.Empty;
        public string ClientPartNumber { get; set; } = string.Empty;
        public string WorkOrder { get; set; } = string.Empty;
        public string LotNumber { get; set; } = string.Empty;
        public string Quantity { get; set; } = string.Empty;
        public string ControlPlan { get; set; } = string.Empty;
        public string Drawing { get; set; } = string.Empty;
        public string Pco { get; set; } = string.Empty;
        public string Pfmea { get; set; } = string.Empty;
        public List<string> MaterialList { get; set; } = new();
        public List<SupervisorDocumentProcessViewModel> Processes { get; set; } = new();
        public string CriticalSpecs { get; set; } = string.Empty;
        public List<SupervisorRevisionHistoryViewModel> RevisionHistory { get; set; } = new();
    }
}
