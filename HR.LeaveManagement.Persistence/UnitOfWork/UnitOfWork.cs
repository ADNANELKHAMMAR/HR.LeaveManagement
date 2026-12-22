using HR.LeaveManagement.Application.Contracts.Persistence;
using Microsoft.EntityFrameworkCore.Storage;

namespace HR.LeaveManagement.Persistence.UnitOfWork
{
    public class UnitofWork : IUnitOfWork
    {
        private readonly HRLeaveManagementDbContext _DbContext;
        private IDbContextTransaction? _transaction;

        public UnitofWork(HRLeaveManagementDbContext dbContext)
        {
            _DbContext = dbContext;
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await _DbContext.SaveChangesAsync(cancellationToken);
        }

        public bool HasActiveTransaction => _transaction != null;

        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction != null)
            {
                throw new InvalidOperationException("A transaction is already in progress.");
            }
            _transaction = await _DbContext.Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction == null)
            {
                return;
            }
            try
            {
                await _transaction.CommitAsync(cancellationToken);
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction == null)
            {
                return;
            }
            try
            {
                await _transaction.RollbackAsync(cancellationToken);
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }
}
