using System;
using System.Collections.Generic;
using System.Text;

namespace EngineeringPMS.Application.DTOs
{
    public class TimesheetEntryResponseDto
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int ProjectNumber { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public DateOnly WorkDate { get; set; }
        public decimal HoursWorked { get; set; }
        public string? Description { get; set; }
    }
}