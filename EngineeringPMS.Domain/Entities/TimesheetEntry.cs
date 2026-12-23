using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EngineeringPMS.Domain.Entities
{
    public class TimesheetEntry
    {
        public int Id { get; set; }

        public DateOnly WorkDate { get; set; } = new DateOnly();

        public decimal HoursWorked { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime LastUpdatedAt { get; set;} = DateTime.UtcNow;



        // Navigation Properties
        public User User { get; set; }
        public Project Project { get; set; }


        // Foreign Key Properties
        [ForeignKey("User")]
        public int UserId { get; set; }

        [ForeignKey("Project")]
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
    }
}
