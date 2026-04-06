// ============================================================
// ViewModel principal para la vista de Análisis Avanzado
// ============================================================
using System.Collections.Generic;

namespace GM_Web.Models
{
    public class AdvancedAnalyticsViewModel
    {
        // ------------------------------------------------------------
        // Filtros generales
        // ------------------------------------------------------------
        public string SelectedLine { get; set; } = "all";
        public string SelectedPeriod { get; set; } = "week";
        public string ActiveTab { get; set; } = "oee";

        // ------------------------------------------------------------
        // Métricas OEE
        // ------------------------------------------------------------
        public decimal OeeAvailability { get; set; }
        public decimal OeePerformance { get; set; }
        public decimal OeeQuality { get; set; }
        public decimal OeeOverall { get; set; }

        // ------------------------------------------------------------
        // Resumen de tiempos muertos
        // ------------------------------------------------------------
        public int TotalDowntimeMinutes { get; set; }
        public decimal MtbfHours { get; set; }
        public decimal MttrHours { get; set; }

        // ------------------------------------------------------------
        // Colecciones para cada análisis
        // ------------------------------------------------------------
        public List<ProductionLineMetricViewModel> ProductionLines { get; set; } = new();
        public List<QualityTrendMetricViewModel> QualityTrend { get; set; } = new();
        public List<ParetoDefectMetricViewModel> ParetoDefects { get; set; } = new();
        public List<CycleTimeMetricViewModel> CycleTimes { get; set; } = new();
        public List<DowntimeMetricViewModel> DowntimeReasons { get; set; } = new();
    }

    // ============================================================
    // Producción por línea
    // ============================================================
    public class ProductionLineMetricViewModel
    {
        public string Line { get; set; } = string.Empty;
        public int Produced { get; set; }
        public int Target { get; set; }
        public decimal Efficiency { get; set; }
    }

    // ============================================================
    // Tendencia de calidad
    // ============================================================
    public class QualityTrendMetricViewModel
    {
        public string Day { get; set; } = string.Empty;
        public decimal Fpy { get; set; }
        public int Defects { get; set; }
    }

    // ============================================================
    // Pareto de defectos
    // ============================================================
    public class ParetoDefectMetricViewModel
    {
        public string Defect { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal Percentage { get; set; }
    }

    // ============================================================
    // Tiempos de ciclo por proceso
    // ============================================================
    public class CycleTimeMetricViewModel
    {
        public string Process { get; set; } = string.Empty;
        public int Average { get; set; }
        public int Target { get; set; }
        public int Variance { get; set; }
    }

    // ============================================================
    // Tiempos muertos por razón
    // ============================================================
    public class DowntimeMetricViewModel
    {
        public string Reason { get; set; } = string.Empty;
        public int Minutes { get; set; }
    }
}