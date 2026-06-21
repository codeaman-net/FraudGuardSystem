using FastEndpoints;
using FraudGuard.Risk.API.Requests;
using FraudGuard.Risk.Application.Services.Abstracts;
using FraudGuard.Risk.Domain;
using FraudGuard.Risk.Domain.Enums;

namespace FraudGuard.Risk.API.Endpoints;

public class GetFraudAlertsEndpoint(IFraudAlertQueryService fraudAlertQueryService) : Endpoint<GetFraudAlertsRequest, BaseResponse>
{
    public override void Configure()
    {
        Get("list");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetFraudAlertsRequest req, CancellationToken ct)
    {
        var result = new BaseResponse();
        switch (req.Key)
        {
            case FraudAlertFilterKey.SenderAccountNumber:
                result = await fraudAlertQueryService.GetFraudAlertDocumentsBySenderAccountAsync(new Guid(req.Value!));
                break;
            case FraudAlertFilterKey.Status:
                if (int.TryParse(req.Value, out int valueInNumber))
                {
                    var status = (FraudAlertStatus)valueInNumber;
                    result = await fraudAlertQueryService.GetFraudAlertDocumentsByStatusAsync(status);
                }
                else
                {
                    result.Success = false;
                    result.Message = "Invalid status value.";
                }
                break;
            default:
                result = await fraudAlertQueryService.GetFraudAlertDocumentsAsync();
                break;
        }

        await Send.OkAsync(result, ct);
    }
}