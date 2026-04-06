namespace TuProyectoMvc.Models
{
    public class StationDisplayViewModel
    {
        public UserSessionViewModel User { get; set; } = new();
        public string SelectedRouteId { get; set; } = string.Empty;
        public string SelectedProcessId { get; set; } = string.Empty;
        public List<StationRouteViewModel> Routes { get; set; } = new();
        public StationRouteViewModel SelectedRoute { get; set; } = new();
        public StationProcessViewModel SelectedProcess { get; set; } = new();
    }
}
