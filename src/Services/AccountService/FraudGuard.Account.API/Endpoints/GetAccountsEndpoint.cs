using FastEndpoints;
using FraudGuard.Account.API.Requests;
using FraudGuard.Account.Application.Services.Abstract;
using FraudGuard.Account.Domain;
using FraudGuard.Account.Domain.Enums;

namespace FraudGuard.Account.API.Endpoints;

public class GetAccountsEndpoint(IAccountQueryService accountQueryService) : Endpoint<GetAccountsRequest, BaseResponse>
{
    public override void Configure()
    {
        Get("list");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetAccountsRequest req, CancellationToken ct)
    {
        var result = new BaseResponse();

        switch (req.Key)
        {
            case AccountFilterKey.Status:
                if (int.TryParse(req.Value, out int status))
                {
                    var enumStatus = (AccountStatus)status;
                    result = await accountQueryService.GetAccountsByStatusAsync(enumStatus);
                }
                break;
            default:
                result = await accountQueryService.GetAccountsAsync();
                break;
        }

        await Send.OkAsync(result, ct);
    }
}