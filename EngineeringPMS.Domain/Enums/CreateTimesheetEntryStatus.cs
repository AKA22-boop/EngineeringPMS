using System;
using System.Collections.Generic;
using System.Text;

namespace EngineeringPMS.Application.Enums
{
    public enum CreateTimesheetEntryStatus
    {
        Success,
        ProjectNotFound,
        InvalidProjectStatus,
        WorkDateOutsideProjectDuration,
        DailyHoursLimitExceeded
    }
}