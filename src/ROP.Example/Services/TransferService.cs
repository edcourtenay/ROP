using EdCourtenay.ROP.Example.Models;

namespace EdCourtenay.ROP.Example.Services;

public class TransferService
{
    private readonly AccountService _accountService;

    public TransferService(AccountService accountService)
    {
        _accountService = accountService;
    }

    public Result<TransferRequest, TransferError> CheckSufficientFunds(TransferRequest request)
    {
        return _accountService.GetAccountBalance(request.AccountFrom) >= request.TransferAmount
            ? request
            : new TransferError.InsufficientFunds();
    }

    public Result<RingfencedTransferRequest, TransferError> RingfenceSourceAmount(TransferRequest request)
    {
        if (request.AccountFrom is ['8', ..])
        {
            return new TransferError.RingfenceTimeout(request.TransferAmount, request.AccountFrom);
        }
        
        return RingfencedTransferRequest.FromTransferRequest(request, Guid.NewGuid().ToString("N"));
    }

    public Result<TransferResult, TransferError> TransferRingfencedAmount(RingfencedTransferRequest request)
    {
        (string accountFrom, string accountTo, decimal transferAmount, string? reference, string ringfenceReference) = request;
        if (!_accountService.TransferFunds(accountFrom, accountTo, transferAmount))
        {
            return new TransferError.TransferNetworkFailure(ringfenceReference);
        }

        return new TransferResult(accountFrom, accountTo, transferAmount,
            reference, ringfenceReference,
            _accountService.GetAccountBalance(accountFrom),
            _accountService.GetAccountBalance(accountTo));
    }
}