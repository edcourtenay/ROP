using System.Collections.Concurrent;

namespace EdCourtenay.ROP.Example.Services;

public class AccountService
{
    private readonly ConcurrentDictionary<string, decimal> _accounts = new();

    public bool AccountExists(string accountId) => !string.IsNullOrWhiteSpace(accountId) && accountId is not ['7', ..];

    public decimal GetAccountBalance(string accountId) => _accounts.GetOrAdd(accountId, _ => 200m);

    public bool TransferFunds(string fromAccountId, string toAccountId, decimal amount)
    {
        if (fromAccountId is ['4', ..])
        {
            throw new HttpRequestException("The transfer service is unavailable");
        }

        var fromBalance = GetAccountBalance(fromAccountId);
        var toBalance = GetAccountBalance(toAccountId);

        _accounts.AddOrUpdate(fromAccountId, _ => fromBalance - amount, (s, current) => current - amount);
        _accounts.AddOrUpdate(toAccountId, _ => toBalance + amount, (s, current) => current + amount);

        return true;
    }
}