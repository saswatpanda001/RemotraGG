using Microsoft.EntityFrameworkCore.Storage;
using Remotra.Core.Interfaces;
using Remotra.Core.Interfaces.Repositories;
using Remotra.Infrastructure.Data.Repositories;

namespace Remotra.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    private IUserRepository? _users;
    private IGameRepository? _games;
    private ICategoryRepository? _categories;
    private IListingRepository? _listings;
    private IOrderRepository? _orders;
    private IEscrowRepository? _escrows;
    private IPaymentRepository? _payments;
    private IMessageRepository? _messages;
    private IConversationRepository? _conversations;
    private IReviewRepository? _reviews;
    private IDisputeRepository? _disputes;
    private IWithdrawalRepository? _withdrawals;
    private IKycDocumentRepository? _kycDocuments;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public IUserRepository Users => _users ??= new UserRepository(_context);
    public IGameRepository Games => _games ??= new GameRepository(_context);
    public ICategoryRepository Categories => _categories ??= new CategoryRepository(_context);
    public IListingRepository Listings => _listings ??= new ListingRepository(_context);
    public IOrderRepository Orders => _orders ??= new OrderRepository(_context);
    public IEscrowRepository Escrows => _escrows ??= new EscrowRepository(_context);
    public IPaymentRepository Payments => _payments ??= new PaymentRepository(_context);
    public IMessageRepository Messages => _messages ??= new MessageRepository(_context);
    public IConversationRepository Conversations => _conversations ??= new ConversationRepository(_context);
    public IReviewRepository Reviews => _reviews ??= new ReviewRepository(_context);
    public IDisputeRepository Disputes => _disputes ??= new DisputeRepository(_context);
    public IWithdrawalRepository Withdrawals => _withdrawals ??= new WithdrawalRepository(_context);
    public IKycDocumentRepository KycDocuments => _kycDocuments ??= new KycDocumentRepository(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction == null)
            throw new InvalidOperationException("No transaction in progress");

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            await _transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await RollbackTransactionAsync(cancellationToken);
            throw;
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
            return;

        await _transaction.RollbackAsync(cancellationToken);
        await _transaction.DisposeAsync();
        _transaction = null;
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
