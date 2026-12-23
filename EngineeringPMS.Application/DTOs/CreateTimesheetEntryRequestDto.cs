using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EngineeringPMS.Application.DTOs
{
    public class CreateTimesheetEntryRequestDto
    {
        [Required]
        public string ProjectName { get; set; } = string.Empty;
        public DateOnly WorkDate { get; set; }

        [Range(0.01, 24)]
        public decimal HoursWorked { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }


    }
}
