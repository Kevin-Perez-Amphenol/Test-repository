namespace TuProyectoMvc.Models
{
    public class ProductionLineViewModel
    {
        public string Name { get; set; } = string.Empty;
        public int Stations { get; set; }
        public int Active { get; set; }
        public int Efficiency { get; set; }
    }
}
