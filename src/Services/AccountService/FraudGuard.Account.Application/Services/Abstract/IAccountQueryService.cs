using FraudGuard.Account.Domain;
using FraudGuard.Account.Domain.Enums;

namespace FraudGuard.Account.Application.Services.Abstract;

public interface IAccountQueryService
{
    Task<BaseResponse> GetAccountByIdAsync(Guid id);
    Task<BaseResponse> GetAccountsAsync();
    Task<BaseResponse> GetAccountsByStatusAsync(AccountStatus status);
}