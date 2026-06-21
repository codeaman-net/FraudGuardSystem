using FastEndpoints;
using FraudGuard.Transaction.API.Requests;
using FraudGuard.Transaction.Application.Dtos;
using FraudGuard.Transaction.Application.Services.Abstract;
using FraudGuard.Transaction.Domain;

namespace FraudGuard.Transaction.API.Endpoints;

public class UpdateStatusEndpoint(ITransactionCommandService transactionService) : Endpoint<UpdateStatusRequest, BaseResponse>
{
    public override void Configure()
    {
        Patch("status/{id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(UpdateStatusRequest req, CancellationToken ct)
    {
        var result = await transactionService.UpdateTransactionStatus(new UpdateTransactionStatusDto { Id = req.Id, Status = req.Status});

        await Send.OkAsync(result, cancellation: ct);
    }
}