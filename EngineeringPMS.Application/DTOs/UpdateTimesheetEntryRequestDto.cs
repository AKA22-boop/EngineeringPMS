using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EngineeringPMS.Application.DTOs
{
    public class UpdateTimesheetEntryRequestDto
    {

        [Range(0.01, 12)]
        public decimal HoursWorked { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }
    }
}
