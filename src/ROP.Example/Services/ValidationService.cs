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

    public Result<TransferRequest, TransferError> ValidateAccounts(TransferRequest request)
    {
        return ValidateFromAccount(request)
            .Bind(ValidateToAccount);
    }
}