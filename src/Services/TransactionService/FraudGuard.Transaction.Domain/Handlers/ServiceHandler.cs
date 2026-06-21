namespace FraudGuard.Transaction.Domain.Handlers;

public abstract class ServiceHandler
{
    protected async Task<BaseResponse> ExecuteAsync(Func<Task<object>> action)
    {
        try
        {
            var data = await action();

            return new BaseResponse
            {
                Success = true,
                Data = data
            };
        }
        catch (Exception ex)
        {
            return new BaseResponse
            {
                Success = false,
                Message = ex.Message
            };
        }
    }
}