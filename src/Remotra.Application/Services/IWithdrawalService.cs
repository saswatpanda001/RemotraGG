using Remotra.Application.Common;
using Remotra.Application.DTOs;

namespace Remotra.Application.Services;

public interface IWithdrawalService
{
    Task<ServiceResult<WithdrawalDto>> RequestAsync(Guid userId, RequestWithdrawalRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<IReadOnlyList<WithdrawalSummaryDto>>> GetUserWithdrawalsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ServiceResult<WithdrawalDto>> GetByIdAsync(Guid userId, Guid withdrawalId, CancellationToken cancellationToken = default);
    Task<ServiceResult> CancelAsync(Guid userId, Guid withdrawalId, CancellationToken cancellationToken = default);
    Task<ServiceResult<WithdrawalBalanceDto>> GetBalanceInfoAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ServiceResult> SaveBankAccountAsync(Guid userId, SaveBankAccountRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult> SaveCryptoWalletAsync(Guid userId, SaveCryptoWalletRequest request, CancellationToken cancellationToken = default);
    Task ProcessPendingWithdrawalsAsync(CancellationToken cancellationToken = default);
}
