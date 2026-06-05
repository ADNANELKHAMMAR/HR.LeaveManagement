using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Identity.Configurations
{
    public class UserRoleConfiguration : IEntityTypeConfiguration<IdentityUserRole<string>>
    {
        public void Configure(EntityTypeBuilder<IdentityUserRole<string>> builder)
        {
            builder.HasData(
                new IdentityUserRole<string>
                {
                    //admin
                    RoleId = "d9ddbe05-0c78-4909-8b25-cf5d727a3a06",
                    UserId = "3e14cfe4-b425-4612-95e1-e6aad18f0c0f"
                },
                new IdentityUserRole<string>
                {
                    //employee
                    RoleId = "87e33682-4387-488a-aac2-99ae42fa5dd9",
                    UserId = "4d7b13b5-6303-468f-be67-c263561c3b6d"
                }
                );
        }

    }
}
