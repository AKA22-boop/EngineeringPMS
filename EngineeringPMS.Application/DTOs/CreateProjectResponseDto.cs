using System;
using System.Collections.Generic;
using System.Text;

namespace EngineeringPMS.Application.DTOs
{
    public sealed class CreateProjectResponseDto
    {
        public int ProjectNumber { get; set; }

        public string ProjectName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }
    }
}
