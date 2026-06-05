using HR.LeaveManagement.Identity.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Identity.DbContext
{
    public class HrLeaveIdentityDbContext : IdentityDbContext<ApplicationUser>
    {
        public HrLeaveIdentityDbContext(DbContextOptions<HrLeaveIdentityDbContext> options)
            :base(options) 
        {
                
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(HrLeaveIdentityDbContext).Assembly);
        }
    }
}
