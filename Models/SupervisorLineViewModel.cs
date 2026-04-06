namespace TuProyectoMvc.Models
{
    public class SupervisorLineViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? CurrentRoute { get; set; }
        public decimal Efficiency { get; set; }
    }
}
