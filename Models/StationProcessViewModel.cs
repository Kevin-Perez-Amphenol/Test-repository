namespace TuProyectoMvc.Models
{
    public class StationProcessViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Step { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string IconClass { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int Progress { get; set; }
        public string TimeRemaining { get; set; } = string.Empty;
        public List<string> Instructions { get; set; } = new();
        public List<StationSpecViewModel> Specs { get; set; } = new();
        public List<string> DocumentLinks { get; set; } = new();
        public List<string> VisualGuides { get; set; } = new();
    }
}
