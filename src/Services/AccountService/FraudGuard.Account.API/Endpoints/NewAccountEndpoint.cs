using FastEndpoints;
using FraudGuard.Account.API.Requests;
using FraudGuard.Account.Application.Dtos;
using FraudGuard.Account.Application.Services.Abstract;
using FraudGuard.Account.Domain;

namespace FraudGuard.Account.API.Endpoints;

public class NewAccountEndpoint(IAccountCommandService accountCommandService) : Endpoint<NewAccountRequest, BaseResponse>
{
    public override void Configure()
    {
        Put("new");
        AllowAnonymous();
    }

    public override async Task HandleAsync(NewAccountRequest req, CancellationToken ct)
    {
        var result = await accountCommandService.CreateAccountAsync(new CreateAccountDto{ Balance = req.Balance, Currency = req.Currency!});

        await Send.OkAsync(result, cancellation: ct);
    }
}