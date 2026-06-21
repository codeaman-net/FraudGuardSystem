using FastEndpoints;
using FraudGuard.Transaction.API.Requests;
using FraudGuard.Transaction.Application.Dtos;
using FraudGuard.Transaction.Application.Services.Abstract;
using FraudGuard.Transaction.Domain;

namespace FraudGuard.Transaction.API.Endpoints;

public class NewTransactionEndpoint(ITransactionCommandService transactionService) : Endpoint<NewTransactionRequest, BaseResponse>
{
    public override void Configure()
    {
        Put("new");
        AllowAnonymous();
    }

    public override async Task HandleAsync(NewTransactionRequest req, CancellationToken ct)
    {
        var result = await transactionService.CreateTransaction(new CreateTransactionDto
        {
            SenderAccountId = req.SenderAccountId,
            ReceiverAccountId = req.ReceiverAccountId,
            Amount = req.Amount,
            ClientIpAddress = req.ClientIpAddress,
            Currency = req.Currency
        });

        await Send.OkAsync(result, ct);
    }
}