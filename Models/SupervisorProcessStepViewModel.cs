namespace TuProyectoMvc.Models
{
    public class SupervisorProcessStepViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Step { get; set; } = string.Empty;
        public string IconClass { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public List<SupervisorFormFieldViewModel> FieldsToFill { get; set; } = new();
    }
}
