using FastEndpoints;
using FraudGuard.Transaction.API.Requests;
using FraudGuard.Transaction.Application.Services.Abstract;
using FraudGuard.Transaction.Domain;
using FraudGuard.Transaction.Domain.Enums;

namespace FraudGuard.Transaction.API.Endpoints;

public class GetTransactionsEndpoint(ITransactionQueryService transactionService) : Endpoint<GetTransactionsRequest, BaseResponse>
{
    public override void Configure()
    {
        Get("list");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetTransactionsRequest req, CancellationToken ct)
    {
        var result = new BaseResponse();
        
        var tryGuidParse = Guid.TryParse(req.Value, out Guid guid);
        var tryParseNumber = int.TryParse(req.Value, out int valueInNumber);

        switch (req.Key)
        {
            case TransactionFilterKey.Sender:
                if (tryGuidParse)
                {
                    result = await transactionService.GetTransactionsBySenderAccountAsync(guid);
                }
                else
                {
                    result.Success = false;
                    result.Message = "Invalid sender number.";
                }
                break;
            case TransactionFilterKey.Receiver:
                if (tryGuidParse)
                {
                    result = await transactionService.GetTransactionsByReceiverAccountAsync(guid);
                }
                else
                {
                    result.Success = false;
                    result.Message = "Invalid receiver number.";
                }
                break;
            case TransactionFilterKey.Status:
                if (tryParseNumber)
                {
                    var status = (TransactionStatus)valueInNumber;
                    result = await transactionService.GetTransactionsByStatusAsync(status);
                }
                else
                {
                    result.Success = false;
                    result.Message = "Invalid status value.";
                }
                break;
            default:
                result = await transactionService.GetTransactionsAsync();
                break;
        }

        await Send.OkAsync(result, ct);
    }
}