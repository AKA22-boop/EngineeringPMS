using Azure.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using EngineeringPMS.Application.DTOs;
using System.Text;

namespace EngineeringPMS.Application.DTOs
{
    public class CreateTimesheetEntryRequestDto
    {

        [Required]
        public int ProjectNumber { get; set; }
        [Required]
        public DateOnly WorkDate { get; set; }
        [Required]
        [Range(0.01, 12)]
        public decimal HoursWorked { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }


        


    }
}
