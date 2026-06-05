using HR.LeaveManagement.Identity.Models;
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
    public class UserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure (EntityTypeBuilder<ApplicationUser> builder)
        {
            var hasher = new PasswordHasher<ApplicationUser>();
            builder.HasData(
                new ApplicationUser
                {
                    Id = "3e14cfe4-b425-4612-95e1-e6aad18f0c0f",
                    Email = "admin@gmail.com",
                    FirstName = "Admin",
                    LastName = "Appl",
                    NormalizedEmail = "ADMIN@GMAIL.COM",
                    PasswordHash = hasher.HashPassword(null, "P@ssword1"),
                    UserName = "Admin117",
                    NormalizedUserName = "ADMIN117",
                    EmailConfirmed = true
                },
                new ApplicationUser
                {
                    Id = "4d7b13b5-6303-468f-be67-c263561c3b6d",
                    Email = "user@gmail.com",
                    FirstName = "KASTREL",
                    LastName = "Window",
                    NormalizedEmail = "USER@GMAIL.COM",
                    PasswordHash = hasher.HashPassword(null, "P@ssword1"),
                    UserName = "Kaso11",
                    NormalizedUserName = "KASO11",
                    EmailConfirmed = true

                }
                );
        }
    }
}
