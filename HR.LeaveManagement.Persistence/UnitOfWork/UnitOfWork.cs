using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Persistence.UnitOfWork
{
    public class UnitofWork : IUnitOfWork
    {
        private readonly HRLeaveManagementDbContext _DbContext;

        public UnitofWork(HRLeaveManagementDbContext dbContext)
        {
            _DbContext = dbContext;
        }

        public async Task  SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await _DbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
