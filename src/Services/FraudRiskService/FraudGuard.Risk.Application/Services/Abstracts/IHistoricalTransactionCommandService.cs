using FraudGuard.Risk.Application.Dtos;

namespace FraudGuard.Risk.Application.Services.Abstracts;

public interface IHistoricalTransactionCommandService
{
    Task CreateHistoricalTransactionDocumentAsync(CreateHistoricalTransactionDto dto);
}