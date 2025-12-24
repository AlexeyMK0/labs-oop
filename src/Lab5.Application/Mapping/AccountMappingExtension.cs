using Lab5.Application.Contracts.Accounts.Model;
using Lab5.Domain.Accounts;

namespace Lab5.Application.Mapping;

public static class AccountMappingExtension
{
    public static AccountDto MapToDto(this Account account)
    {
        return new AccountDto(account.Id.Value, account.Balance.MapToDto());
    }
}