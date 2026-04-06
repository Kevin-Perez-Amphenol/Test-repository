using System.Collections.Generic;

namespace TuProyectoMvc.Models
{
    public class ReportsViewModel
    {
        public string ActiveTab { get; set; } = "templates";
        public List<ReportTemplateViewModel> Templates { get; set; } = new();
        public List<GeneratedReportViewModel> GeneratedReports { get; set; } = new();
        public List<ScheduledReportViewModel> ScheduledReports { get; set; } = new();
        public List<QualityMetricViewModel> Metrics { get; set; } = new();
    }

    public class ReportTemplateViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public string Format { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public class GeneratedReportViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string GeneratedAt { get; set; } = string.Empty;
        public string GeneratedBy { get; set; } = string.Empty;
        public string Format { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public class ScheduledReportViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Schedule { get; set; } = string.Empty;
        public string NextRun { get; set; } = string.Empty;
        public string Delivery { get; set; } = string.Empty;
        public string Owner { get; set; } = string.Empty;
    }
}
