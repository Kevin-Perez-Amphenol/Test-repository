// ============================================================
// ViewModel principal para la vista de Control de Calidad
// ============================================================
using System.Collections.Generic;

namespace GM_Web.Models
{
    public class QualityControlViewModel
    {
        // ------------------------------------------------------------
        // Filtros generales de la vista
        // ------------------------------------------------------------
        public string SearchTerm { get; set; } = string.Empty;
        public string ActiveTab { get; set; } = "pending";

        // ------------------------------------------------------------
        // KPIs superiores
        // ------------------------------------------------------------
        public int PendingInspectionCount { get; set; }
        public int ApprovedTodayCount { get; set; }
        public decimal ApprovalRate { get; set; }
        public int DefectsFoundCount { get; set; }

        // ------------------------------------------------------------
        // Colecciones por pestaña
        // ------------------------------------------------------------
        public List<QualityBatchViewModel> PendingBatches { get; set; } = new();
        public List<QualityBatchViewModel> ApprovedBatches { get; set; } = new();
        public List<QualityBatchViewModel> RejectedBatches { get; set; } = new();

        // ------------------------------------------------------------
        // Datos de análisis
        // ------------------------------------------------------------
        public int AnalyticsApproved { get; set; }
        public int AnalyticsRejected { get; set; }
        public int AnalyticsPending { get; set; }

        public List<QualityDefectMetricViewModel> DefectMetrics { get; set; } = new();
    }

    // ============================================================
    // Modelo de lote para inspección
    // ============================================================
    public class QualityBatchViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string PartNumber { get; set; } = string.Empty;
        public string Client { get; set; } = string.Empty;
        public int Quantity { get; set; }

        public string Supervisor { get; set; } = string.Empty;
        public string Inspector { get; set; } = string.Empty;
        public string Line { get; set; } = string.Empty;

        public int Processes { get; set; }
        public int CompletedProcesses { get; set; }

        public decimal QualityScore { get; set; }

        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;

        public string CompletedDate { get; set; } = string.Empty;
        public string ApprovedDate { get; set; } = string.Empty;
        public string RejectedDate { get; set; } = string.Empty;

        public int Defects { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    // ============================================================
    // Modelo para métricas de defectos por proceso
    // ============================================================
    public class QualityDefectMetricViewModel
    {
        public string ProcessName { get; set; } = string.Empty;
        public decimal Percentage { get; set; }
    }
}