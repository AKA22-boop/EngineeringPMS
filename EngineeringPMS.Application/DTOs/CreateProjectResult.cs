using System;
using System.Collections.Generic;
using System.Text;

namespace EngineeringPMS.Application.DTOs
{
    public sealed class CreateProjectResult
    {

        public int ProjectNumber { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; } = string.Empty;

        public DateTime StartDate { get; set; } 
        public DateTime EndDate { get; set; } 


    }
}
