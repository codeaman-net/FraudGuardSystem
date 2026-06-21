using FastEndpoints;
using FraudGuard.Account.API.Requests;
using FraudGuard.Account.Application.Dtos;
using FraudGuard.Account.Application.Services.Abstract;
using FraudGuard.Account.Domain;

namespace FraudGuard.Account.API.Endpoints;

public class CreditToAccount(IAccountCommandService accountCommandService) : Endpoint<UpdateBalanceRequest, BaseResponse>
{
    public override void Configure()
    {
        Patch("credit/{id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(UpdateBalanceRequest req, CancellationToken ct)
    {
        var result = await accountCommandService.CreditToAccountAsync(new UpdateBalanceDto{Id = req.Id, Balance = req.Balance});

        await Send.OkAsync(result, cancellation: ct);
    }
}