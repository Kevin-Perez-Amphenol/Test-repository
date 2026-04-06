using System.Collections.Generic;

namespace TuProyectoMvc.Models
{
    public class RouteSheetViewModel
    {
        public string RouteNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Revision { get; set; } = string.Empty;
        public string PartNumber { get; set; } = string.Empty;
        public string Client { get; set; } = string.Empty;
        public string WorkOrder { get; set; } = string.Empty;
        public string Quantity { get; set; } = string.Empty;
        public string CurrentStation { get; set; } = string.Empty;
        public int ProgressPercent { get; set; }
        public List<RouteSheetStepViewModel> Steps { get; set; } = new();
        public List<string> Materials { get; set; } = new();
        public List<string> Instructions { get; set; } = new();
    }

    public class RouteSheetStepViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string IconClass { get; set; } = string.Empty;
    }
}
