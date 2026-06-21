using FastEndpoints;
using FraudGuard.Transaction.API.Requests;
using FraudGuard.Transaction.Application.Services.Abstract;
using FraudGuard.Transaction.Domain;

namespace FraudGuard.Transaction.API.Endpoints;

public class GetTransactionEndpoint(ITransactionQueryService transactionService) : Endpoint<GetTransactionRequest, BaseResponse>
{
    public override void Configure()
    {
        Get("{id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetTransactionRequest req, CancellationToken ct)
    {
        var result = await transactionService.GetTransactionByIdAsync(req.Id);

        await Send.OkAsync(result, ct);
    }
}