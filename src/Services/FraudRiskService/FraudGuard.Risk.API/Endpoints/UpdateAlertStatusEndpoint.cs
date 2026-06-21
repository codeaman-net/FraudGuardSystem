using FastEndpoints;
using FraudGuard.Risk.API.Requests;
using FraudGuard.Risk.Application.Dtos;
using FraudGuard.Risk.Application.Services.Abstracts;
using FraudGuard.Risk.Domain;

namespace FraudGuard.Risk.API.Endpoints;

public class UpdateAlertStatusEndpoint(IFraudAlertCommandService fraudAlertCommandService) : Endpoint<UpdateAlertStatusRequest, BaseResponse>
{
    public override void Configure()
    {
        Patch("status/{transactionId}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(UpdateAlertStatusRequest req, CancellationToken ct)
    {
        var result = await fraudAlertCommandService.UpdateFraudAlertDocumentAsync(new UpdateFraudAlertDto { TransactionId = req.TransactionId, Status = req.Status});

        await Send.OkAsync(result, ct);
    }
}