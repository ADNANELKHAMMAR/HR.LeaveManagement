using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HR.LeaveManagement.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPublicHolidays : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NumberOfDays",
                table: "leaveRequests",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "publicHolidays",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "date", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateModified = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_publicHolidays", x => x.Id);
                });


            migrationBuilder.CreateIndex(
                name: "IX_publicHolidays_Date",
                table: "publicHolidays",
                column: "Date",
                unique: true);

            // Start with the standard holidays for 2026 and 2027, the dates the old built-in list covered.
            // Admins can change them from the Public holidays page.
            migrationBuilder.Sql(@"INSERT INTO publicHolidays (Date, Name, DateCreated, DateModified) VALUES
                ('2026-01-01', N'New Year''s Day', SYSDATETIME(), SYSDATETIME()),
                ('2026-04-06', N'Easter Monday', SYSDATETIME(), SYSDATETIME()),
                ('2026-05-01', N'Labour Day', SYSDATETIME(), SYSDATETIME()),
                ('2026-05-08', N'Victory in Europe Day', SYSDATETIME(), SYSDATETIME()),
                ('2026-05-14', N'Ascension Day', SYSDATETIME(), SYSDATETIME()),
                ('2026-05-25', N'Whit Monday', SYSDATETIME(), SYSDATETIME()),
                ('2026-07-14', N'Bastille Day', SYSDATETIME(), SYSDATETIME()),
                ('2026-08-15', N'Assumption Day', SYSDATETIME(), SYSDATETIME()),
                ('2026-11-01', N'All Saints'' Day', SYSDATETIME(), SYSDATETIME()),
                ('2026-11-11', N'Armistice Day', SYSDATETIME(), SYSDATETIME()),
                ('2026-12-25', N'Christmas Day', SYSDATETIME(), SYSDATETIME()),
                ('2027-01-01', N'New Year''s Day', SYSDATETIME(), SYSDATETIME()),
                ('2027-03-29', N'Easter Monday', SYSDATETIME(), SYSDATETIME()),
                ('2027-05-01', N'Labour Day', SYSDATETIME(), SYSDATETIME()),
                ('2027-05-06', N'Ascension Day', SYSDATETIME(), SYSDATETIME()),
                ('2027-05-08', N'Victory in Europe Day', SYSDATETIME(), SYSDATETIME()),
                ('2027-05-17', N'Whit Monday', SYSDATETIME(), SYSDATETIME()),
                ('2027-07-14', N'Bastille Day', SYSDATETIME(), SYSDATETIME()),
                ('2027-08-15', N'Assumption Day', SYSDATETIME(), SYSDATETIME()),
                ('2027-11-01', N'All Saints'' Day', SYSDATETIME(), SYSDATETIME()),
                ('2027-11-11', N'Armistice Day', SYSDATETIME(), SYSDATETIME()),
                ('2027-12-25', N'Christmas Day', SYSDATETIME(), SYSDATETIME())");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "publicHolidays");

            migrationBuilder.DropColumn(
                name: "NumberOfDays",
                table: "leaveRequests");

        }
    }
}
