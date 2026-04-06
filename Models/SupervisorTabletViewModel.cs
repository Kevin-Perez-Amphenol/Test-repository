namespace TuProyectoMvc.Models
{
    public class SupervisorTabletViewModel
    {
        public UserSessionViewModel User { get; set; } = new();
        public string SelectedLineId { get; set; } = string.Empty;
        public string SelectedRouteId { get; set; } = string.Empty;
        public string SelectedStepId { get; set; } = string.Empty;
        public string Tab { get; set; } = "process";
        public List<SupervisorLineViewModel> Lines { get; set; } = new();
        public List<SupervisorRouteViewModel> Routes { get; set; } = new();
        public SupervisorLineViewModel SelectedLine { get; set; } = new();
        public SupervisorRouteViewModel SelectedRoute { get; set; } = new();
        public SupervisorProcessStepViewModel SelectedStep { get; set; } = new();
        public SupervisorDocumentViewModel Document { get; set; } = new();
    }
}
