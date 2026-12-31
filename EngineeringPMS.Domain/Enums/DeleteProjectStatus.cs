using System;
using System.Collections.Generic;
using System.Text;

namespace EngineeringPMS.Domain.Enums
{
    public enum DeleteProjectStatus
    {
        Success,
        NotFound,
        HasRelatedTimesheetEntries
    }

}
