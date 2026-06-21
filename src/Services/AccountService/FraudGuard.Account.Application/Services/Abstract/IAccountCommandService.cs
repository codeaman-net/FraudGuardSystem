using FraudGuard.Account.Application.Dtos;
using FraudGuard.Account.Domain;

namespace FraudGuard.Account.Application.Services.Abstract;

public interface IAccountCommandService
{
    Task<BaseResponse> CreateAccountAsync(CreateAccountDto dto);
    Task<BaseResponse> CreditToAccountAsync(UpdateBalanceDto dto);
    Task<BaseResponse> DebitFromAccountAsync(UpdateBalanceDto dto);
    Task<BaseResponse> UpdateStatusAsync(UpdateStatusDto dto);
}