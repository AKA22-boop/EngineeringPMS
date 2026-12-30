using EngineeringPMS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EngineeringPMS.Application.DTOs
{
    public sealed class DeleteTimesheetEntryResult
    {
        public DeleteTimesheetEntryStatus Status { get; set; }
    }
}