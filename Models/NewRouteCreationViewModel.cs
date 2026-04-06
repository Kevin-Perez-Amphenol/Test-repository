using System.Collections.Generic;

namespace TuProyectoMvc.Models
{
    public class NewRouteCreationViewModel
    {
        public string DocumentType { get; set; } = "route";
        public string RouteNumber { get; set; } = string.Empty;
        public string PartNumber { get; set; } = string.Empty;
        public string Client { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public List<NewRouteProcessViewModel> Processes { get; set; } = new();
        public List<string> AvailableAreas { get; set; } = new();
        public List<string> AvailableDepartments { get; set; } = new();
    }

    public class NewRouteProcessViewModel
    {
        public int Step { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Machine { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}
