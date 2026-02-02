using Remotra.Core.Interfaces.Repositories;

namespace Remotra.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    IGameRepository Games { get; }
    ICategoryRepository Categories { get; }
    IListingRepository Listings { get; }
    IOrderRepository Orders { get; }
    IEscrowRepository Escrows { get; }
    IPaymentRepository Payments { get; }
    IMessageRepository Messages { get; }
    IConversationRepository Conversations { get; }
    IReviewRepository Reviews { get; }
    IDisputeRepository Disputes { get; }
    IWithdrawalRepository Withdrawals { get; }
    IKycDocumentRepository KycDocuments { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
