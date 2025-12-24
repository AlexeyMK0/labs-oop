using Lab5.Application.Interfaces.Persistence.Queries;
using Lab5.Application.Interfaces.Persistence.Repositories;
using Lab5.Domain.Accounts;

namespace Lab5.Infrastructure.Persistence.Repositories;

public class AccountRepository : IAccountRepository
{
    private static long _currentId = 1;

    private readonly Dictionary<AccountId, Account> _values = [];

    public Account Add(Account account)
    {
        account = new Account(new AccountId(_currentId++), account.PinCode, account.Balance);
        _values.Add(account.Id, account);
        return account;
    }

    public void Update(Account account)
    {
        if (!_values.ContainsKey(account.Id))
            throw new InvalidOperationException("Account not found");

        _values[account.Id] = account;
    }

    public IEnumerable<Account> Query(AccountQuery query)
    {
        return _values.Values
            .Where(account => query.AccountIds is [] || query.AccountIds.Contains(account.Id));
    }
}