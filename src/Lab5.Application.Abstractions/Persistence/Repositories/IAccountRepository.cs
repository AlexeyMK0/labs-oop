using Lab5.Application.Interfaces.Persistence.Queries;
using Lab5.Domain.Accounts;

namespace Lab5.Application.Interfaces.Persistence.Repositories;

public interface IAccountRepository
{
    Account Add(Account account);

    void Update(Account account);

    IEnumerable<Account> Query(AccountQuery query);
}