using EngineeringPMS.Application.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EngineeringPMS.Application.DTOs
{
    public sealed class CreateTimesheetEntryResult
    {

        public CreateTimesheetEntryStatus Status { get; set; }

        public TimesheetEntryResponseDto? Data { get; set; }

        public int EntryId { get; set; }

    }
}
