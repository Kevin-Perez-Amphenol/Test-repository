using System.Collections.Generic;

namespace TuProyectoMvc.Models
{
    public class ControlPlanDisplayViewModel
    {
        public string SearchTerm { get; set; } = string.Empty;
        public string SelectedPlanId { get; set; } = string.Empty;
        public string SelectedProcessNumber { get; set; } = string.Empty;
        public List<ControlPlanDisplayItemViewModel> Plans { get; set; } = new();
        public ControlPlanDisplayItemViewModel SelectedPlan { get; set; } = new();
        public ControlPlanDisplayProcessViewModel? SelectedProcess { get; set; }
    }

    public class ControlPlanDisplayItemViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string PlanNumber { get; set; } = string.Empty;
        public string PartNumber { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Client { get; set; } = string.Empty;
        public string Industry { get; set; } = string.Empty;
        public string Revision { get; set; } = string.Empty;
        public string OriginalDate { get; set; } = string.Empty;
        public string RevisionDate { get; set; } = string.Empty;
        public string KeyContact { get; set; } = string.Empty;
        public string Supplier { get; set; } = string.Empty;
        public string Plant { get; set; } = string.Empty;
        public List<string> Team { get; set; } = new();
        public List<ControlPlanDisplayProcessViewModel> Processes { get; set; } = new();
    }

    public class ControlPlanDisplayProcessViewModel
    {
        public string ProcessNumber { get; set; } = string.Empty;
        public string ProcessName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Equipment { get; set; } = string.Empty;
        public string Characteristics { get; set; } = string.Empty;
        public string Specification { get; set; } = string.Empty;
        public string Tolerance { get; set; } = string.Empty;
        public string Technique { get; set; } = string.Empty;
        public string SampleSize { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
        public string ControlMethod { get; set; } = string.Empty;
        public string ReactionPlan { get; set; } = string.Empty;
        public bool SpecialCharacteristic { get; set; }
    }
}
