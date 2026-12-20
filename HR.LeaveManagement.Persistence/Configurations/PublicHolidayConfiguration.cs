using HR.LeaveManagement.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HR.LeaveManagement.Persistence.Configurations
{
    public class PublicHolidayConfiguration : IEntityTypeConfiguration<PublicHoliday>
    {
        public void Configure(EntityTypeBuilder<PublicHoliday> builder)
        {
            builder.Property(p => p.Date).HasColumnType("date");
            builder.HasIndex(p => p.Date).IsUnique();   // one holiday per day
            builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
        }
    }
}
