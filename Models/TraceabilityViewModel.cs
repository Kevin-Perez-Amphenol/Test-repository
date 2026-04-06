using System.Collections.Generic;

namespace TuProyectoMvc.Models
{
    public class TraceabilityViewModel
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string ActiveTab { get; set; } = "materials";
        public TraceabilityProductViewModel Product { get; set; } = new();
        public List<TraceabilityMaterialViewModel> Materials { get; set; } = new();
        public List<TraceabilityProcessViewModel> Processes { get; set; } = new();
        public List<TraceabilityQualityCheckViewModel> QualityChecks { get; set; } = new();
        public List<TraceabilityPersonnelViewModel> Personnel { get; set; } = new();
    }

    public class TraceabilityProductViewModel
    {
        public string LotNumber { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string PartNumber { get; set; } = string.Empty;
        public string Client { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string BuildDate { get; set; } = string.Empty;
        public string WorkOrder { get; set; } = string.Empty;
        public string Route { get; set; } = string.Empty;
    }

    public class TraceabilityMaterialViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Lot { get; set; } = string.Empty;
        public string Supplier { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }

    public class TraceabilityProcessViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Station { get; set; } = string.Empty;
        public string Operator { get; set; } = string.Empty;
        public string Timestamp { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Result { get; set; } = string.Empty;
    }

    public class TraceabilityQualityCheckViewModel
    {
        public string Checkpoint { get; set; } = string.Empty;
        public string Result { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string Inspector { get; set; } = string.Empty;
        public string Timestamp { get; set; } = string.Empty;
    }

    public class TraceabilityPersonnelViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Certification { get; set; } = string.Empty;
        public string Shift { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
