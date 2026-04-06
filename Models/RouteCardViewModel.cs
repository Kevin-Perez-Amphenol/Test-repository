namespace TuProyectoMvc.Models
{
    public class RouteCardViewModel
    {
        public string RouteCode { get; set; } = string.Empty;
        public string PartNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Client { get; set; } = string.Empty;
        public string Line { get; set; } = string.Empty;
        public int Progress { get; set; }
        public string ProgressLabel { get; set; } = string.Empty;
        public string OperatorCount { get; set; } = string.Empty;
        public string IssueLabel { get; set; } = string.Empty;
        public bool HasIssue { get; set; }
    }
}
