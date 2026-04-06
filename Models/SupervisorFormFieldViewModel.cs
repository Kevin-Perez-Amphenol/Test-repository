namespace TuProyectoMvc.Models
{
    public class SupervisorFormFieldViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string Type { get; set; } = "text";
        public bool Required { get; set; }
        public string Placeholder { get; set; } = string.Empty;
        public List<string> Options { get; set; } = new();
        public string Value { get; set; } = string.Empty;
    }
}
