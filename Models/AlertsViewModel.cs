using System;
using System.Collections.Generic;

namespace TuProyectoMvc.Models
{
    public class AlertsViewModel
    {
        public string FilterType { get; set; } = "all";
        public string FilterPriority { get; set; } = "all";
        public string FilterStatus { get; set; } = "Pendiente";
        public string SearchTerm { get; set; } = string.Empty;
        public List<AlertItemViewModel> Alerts { get; set; } = new();
        public List<AlertRuleViewModel> Rules { get; set; } = new();
        public List<NotificationChannelViewModel> NotificationChannels { get; set; } = new();
        public int PendingCount { get; set; }
        public int HighPriorityCount { get; set; }
        public int ResolvedToday { get; set; }
    }

    public class AlertItemViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string AssignedTo { get; set; } = string.Empty;
        public string CreatedAt { get; set; } = string.Empty;
        public string EntityId { get; set; } = string.Empty;
    }

    public class AlertRuleViewModel
    {
        public string Title { get; set; } = string.Empty;
        public string Condition { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public bool Enabled { get; set; }
    }

    public class NotificationChannelViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public string Events { get; set; } = string.Empty;
        public bool Enabled { get; set; }
    }
}
