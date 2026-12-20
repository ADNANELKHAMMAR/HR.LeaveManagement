namespace HR.LeaveManagement.Application.Features.PublicHoliday.Queries.GetPublicHolidays
{
    public class PublicHolidayDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
