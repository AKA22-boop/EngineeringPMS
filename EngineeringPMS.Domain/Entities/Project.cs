using EngineeringPMS.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace EngineeringPMS.Domain.Entities
{
    public class Project
    {
        public int Id { get; set; }

        public int ProjectNumber { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; } = string.Empty;

        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime EndDate { get; set; } = DateTime.UtcNow.AddMonths(1);

        public ProjectStatus Status { get; set; } = ProjectStatus.Active;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties

        public IEnumerable<TimesheetEntry> TimesheetEntries { get; set; } = new List<TimesheetEntry>();

    }
}
