using FastEndpoints;
using FraudGuard.Account.API.Requests;
using FraudGuard.Account.Application.Services.Abstract;
using FraudGuard.Account.Domain;

namespace FraudGuard.Account.API.Endpoints;

public class GetAccountByIdEndpoint(IAccountQueryService accountQueryService) : Endpoint<GetAccountByIdRequest, BaseResponse>
{
    public override void Configure()
    {
        Get("{id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetAccountByIdRequest req, CancellationToken ct)
    {
        var result = await accountQueryService.GetAccountByIdAsync(req.Id);

        await Send.OkAsync(result, cancellation: ct);
    }
}