// Estos modelos comparten métricas y series simples entre múltiples vistas.
using System.Collections.Generic;

namespace TuProyectoMvc.Models
{
    // Tarjeta KPI reutilizable en vistas como Control Plan, Process Tracking y Reports.
    public class QualityMetricViewModel
    {
        // Título principal de la tarjeta.
        public string Label { get; set; } = string.Empty;

        // Valor visible de la métrica.
        public string Value { get; set; } = string.Empty;

        // Texto secundario o aclaración de la métrica.
        public string Subtitle { get; set; } = string.Empty;

        // Clase CSS del icono de Font Awesome.
        public string IconClass { get; set; } = string.Empty;

        // Clase CSS para el acento visual de la tarjeta.
        public string AccentClass { get; set; } = string.Empty;
    }

    // Serie ligera para barras, listados o pequeños análisis.
    public class AnalyticsSeriesViewModel
    {
        // Etiqueta del punto o categoría.
        public string Label { get; set; } = string.Empty;

        // Valor numérico de la categoría.
        public decimal Value { get; set; }

        // Texto secundario mostrado junto al valor.
        public string Subtitle { get; set; } = string.Empty;
    }
}
