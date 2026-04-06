using System.Collections.Generic;

namespace TuProyectoMvc.Models
{
    public class ProcessTrackingViewModel
    {
        public string ActiveTab { get; set; } = "timeline";
        public string SelectedLotId { get; set; } = string.Empty;
        public List<TrackedLotViewModel> Lots { get; set; } = new();
        public TrackedLotViewModel SelectedLot { get; set; } = new();
        public List<TrackedStepViewModel> Steps { get; set; } = new();
        public List<QualityMetricViewModel> Metrics { get; set; } = new();
        public List<string> Alerts { get; set; } = new();
        public List<AnalyticsSeriesViewModel> Bottlenecks { get; set; } = new();
    }

    public class TrackedLotViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string PartNumber { get; set; } = string.Empty;
        public string Client { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Line { get; set; } = string.Empty;
        public string ProgressLabel { get; set; } = string.Empty;
    }

    public class TrackedStepViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string Operator { get; set; } = string.Empty;
        public string Timestamp { get; set; } = string.Empty;
    }
}
