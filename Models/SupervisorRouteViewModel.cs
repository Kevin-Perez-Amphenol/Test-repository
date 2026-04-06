namespace TuProyectoMvc.Models
{
    public class SupervisorRouteViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string PartNumber { get; set; } = string.Empty;
        public string Client { get; set; } = string.Empty;
        public int Processes { get; set; }
        public string EstimatedTime { get; set; } = string.Empty;
        public string ControlPlan { get; set; } = string.Empty;
        public List<SupervisorProcessStepViewModel> ProcessSteps { get; set; } = new();
    }
}
