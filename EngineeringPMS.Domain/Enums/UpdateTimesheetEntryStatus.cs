
namespace EngineeringPMS.Domain.Enums
{
    public enum UpdateTimesheetEntryStatus
    {
        Success,
        NotFound,
        Forbidden,
        DailyHoursLimitExceeded,
        ProjectNotFound,
        InvalidProjectStatus
    }
}