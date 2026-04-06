namespace TuProyectoMvc.Models
{
    public class SupervisorDocumentProcessViewModel
    {
        public string Step { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<string> SubSteps { get; set; } = new();
    }
}
