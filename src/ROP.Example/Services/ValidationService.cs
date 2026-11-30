using EdCourtenay.ROP.Example.Models;

namespace EdCourtenay.ROP.Example.Services;

public class ValidationService
{
    private readonly AccountService _accountService;

    public ValidationService(AccountService accountService)
    {
        _accountService = accountService;
    }

    private Result<TransferRequest, TransferError> ValidateFromAccount(TransferRequest request)
    {
        return _accountService.AccountExists(request.AccountFrom)
            ? request
            : new TransferError.AccountNotRecognised("AccountFrom", request.AccountFrom);
    }

    private Result<TransferRequest, TransferError> ValidateToAccount(TransferRequest request)
    {
        return _accountService.AccountExists(request.AccountTo)
            ? request
            : new TransferError.AccountNotRecognised("AccountTo", request.AccountTo);
    }

    private Result<TransferRequest, TransferError> ValidateAmount(TransferRequest request)
    {
        return request.TransferAmount > 0
            ? request
            : new TransferError.InvalidTransferAmount(request.TransferAmount);
    }

    public Result<TransferRequest, TransferError> ValidateRequest(TransferRequest request)
    {
        return ValidateFromAccount(request)
            .Bind(ValidateToAccount)
            .Bind(ValidateAmount);
    }
}