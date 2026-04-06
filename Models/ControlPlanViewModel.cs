using System.Collections.Generic;

namespace TuProyectoMvc.Models
{
    public class ControlPlanViewModel
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string PlanNumber { get; set; } = string.Empty;
        public string PartNumber { get; set; } = string.Empty;
        public string Client { get; set; } = string.Empty;
        public string Revision { get; set; } = string.Empty;
        public string Owner { get; set; } = string.Empty;
        public List<ControlPlanRowViewModel> Rows { get; set; } = new();
        public List<string> TeamMembers { get; set; } = new();
        public List<QualityMetricViewModel> Metrics { get; set; } = new();
    }

    public class ControlPlanRowViewModel
    {
        public string ProcessNumber { get; set; } = string.Empty;
        public string ProcessName { get; set; } = string.Empty;
        public string Characteristics { get; set; } = string.Empty;
        public string Specification { get; set; } = string.Empty;
        public string Method { get; set; } = string.Empty;
        public string Sample { get; set; } = string.Empty;
        public string ReactionPlan { get; set; } = string.Empty;
        public bool SpecialCharacteristic { get; set; }
    }
}
