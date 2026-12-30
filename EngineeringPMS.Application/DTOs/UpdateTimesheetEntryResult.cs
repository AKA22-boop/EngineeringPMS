using System;
using System.Collections.Generic;
using System.Text;
using EngineeringPMS.Domain.Enums;

namespace EngineeringPMS.Application.DTOs
{
    public sealed class UpdateTimesheetEntryResult
    {
        public UpdateTimesheetEntryStatus Status { get; set; }

        public TimesheetEntryResponseDto? Data { get; set; }

        public int EntryId { get; set; }
    }
}
