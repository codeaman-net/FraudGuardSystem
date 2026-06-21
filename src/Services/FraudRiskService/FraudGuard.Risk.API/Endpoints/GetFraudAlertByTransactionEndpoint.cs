using FastEndpoints;
using FraudGuard.Risk.API.Requests;
using FraudGuard.Risk.Application.Services.Abstracts;
using FraudGuard.Risk.Domain;

namespace FraudGuard.Risk.API.Endpoints;

public class GetFraudAlertByTransactionEndpoint(IFraudAlertQueryService fraudAlertQueryService) : Endpoint<GetFraudAlertByTransactionRequest, BaseResponse>
{
    public override void Configure()
    {
        Get("{transactionId}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetFraudAlertByTransactionRequest req, CancellationToken ct)
    {
        var result = await fraudAlertQueryService.GetFraudAlertDocumentByTransactionAsync(req.TransactionId);

        await Send.OkAsync(result, ct);
    }
}