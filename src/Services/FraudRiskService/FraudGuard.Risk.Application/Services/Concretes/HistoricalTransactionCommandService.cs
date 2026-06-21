using FraudGuard.Risk.Application.Dtos;
using FraudGuard.Risk.Application.Services.Abstracts;
using FraudGuard.Risk.Domain.Entities;
using FraudGuard.Risk.Domain.Handlers;
using FraudGuard.Risk.Domain.Repositories;

namespace FraudGuard.Risk.Application.Services.Concretes;

public class HistoricalTransactionCommandService(IHistoricalTransactionRepository historicalTransactionRepository) : ServiceHadler, IHistoricalTransactionCommandService
{
    public async Task CreateHistoricalTransactionDocumentAsync(CreateHistoricalTransactionDto dto)
    {
        try
        {
            await historicalTransactionRepository.CreateAsync(new HistoricalTransactionDocument
            {
                SenderAccountId = dto.SenderAccountId,
                ReceiverAccountId = dto.ReceiverAccountId,
                Amount = dto.Amount,
                ClientIpAddress = dto.ClientIpAddress,
                Currency = dto.Currency,
                TransactionId = dto.TransactionId,
                MadeAt = dto.MadeAt
            });
        }
        catch (Exception)
        {
            throw;
        }
    }
}