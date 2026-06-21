using FastEndpoints;
using FraudGuard.Account.API.Requests;
using FraudGuard.Account.Application.Dtos;
using FraudGuard.Account.Application.Services.Abstract;
using FraudGuard.Account.Domain;

namespace FraudGuard.Account.API.Endpoints;

public class UpdateStatusEndpoint(IAccountCommandService accountCommandService) : Endpoint<UpdateStatusRequest, BaseResponse>
{
    public override void Configure()
    {
        Patch("status/{id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(UpdateStatusRequest req, CancellationToken ct)
    {
        var result = await accountCommandService.UpdateStatusAsync(new UpdateStatusDto{ Id = req.Id, Status = req.Status});

        await Send.OkAsync(result, cancellation: ct);
    }
}