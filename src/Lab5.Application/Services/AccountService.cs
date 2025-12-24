using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Contracts.Accounts.Model;
using Lab5.Application.Contracts.Accounts.Operations;
using Lab5.Application.Interfaces.Persistence;
using Lab5.Application.Interfaces.Persistence.Queries;
using Lab5.Application.Mapping;
using Lab5.Domain.Accounts;
using Lab5.Domain.Sessions;
using Lab5.Domain.ValueObjects;

namespace Lab5.Application.Services;

public class AccountService : IAccountService
{
    private readonly IPersistenceContext _context;

    public AccountService(IPersistenceContext context)
    {
        _context = context;
    }

    public CreateAccount.Response CreateAccount(CreateAccount.Request request)
    {
        var sessionId = new SessionId(request.SessionId);
        var pinCode = new PinCode(request.PinCode);

        AdminSession? adminSession = _context.AdminSessions
            .Query(SessionQuery.Build(builder => builder.WithSessionId(sessionId)))
            .SingleOrDefault();
        if (adminSession is null)
            return new CreateAccount.Response.Failure("Session not found");

        var account = new Account(AccountId.Default, pinCode, Money.Zero);
        account = _context.Accounts.Add(account);

        ArchiveOperation("create-account", DateTimeOffset.Now, account.Id, sessionId);

        return new CreateAccount.Response.Success(account.MapToDto());
    }

    public CheckBalance.Response CheckBalance(CheckBalance.Request request)
    {
        var sessionId = new SessionId(request.SessionId);

        UserSession? userSession = _context.UserSessions
            .Query(SessionQuery.Build(builder => builder.WithSessionId(sessionId)))
            .SingleOrDefault();
        if (userSession is null)
            return new CheckBalance.Response.Failure("Session not found");

        Account? account = _context.Accounts
            .Query(AccountQuery.Build(builder => builder.WithAccountId(userSession.AccountId)))
            .SingleOrDefault();
        if (account is null)
            return new CheckBalance.Response.Failure("Account not found");

        ArchiveOperation("check-balance", DateTimeOffset.Now, account.Id, sessionId);

        return new CheckBalance.Response.Success(account.Balance.MapToDto());
    }

    public WithdrawMoney.Response WithdrawMoney(WithdrawMoney.Request request)
    {
        if (request.Amount < 0)
            return new WithdrawMoney.Response.Failure("Withdraw amount cannot be negative");

        var sessionId = new SessionId(request.SessionId);
        var money = new Money(request.Amount);

        UserSession? userSession = _context.UserSessions
            .Query(SessionQuery.Build(builder => builder.WithSessionId(sessionId)))
            .SingleOrDefault();
        if (userSession is null)
            return new WithdrawMoney.Response.Failure("Session not found");

        Account? account = _context.Accounts
            .Query(AccountQuery.Build(builder => builder.WithAccountId(userSession.AccountId)))
            .SingleOrDefault();
        if (account is null)
            return new WithdrawMoney.Response.Failure("Account not found");

        ArchiveOperation("withdraw-money", DateTimeOffset.Now, account.Id, sessionId);

        if (account.Balance.Value < request.Amount)
            return new WithdrawMoney.Response.Failure("Trying to withdraw more than available");

        var newAccount = new Account(account.Id, account.PinCode, account.Balance.DecreaseBy(money));
        _context.Accounts.Update(newAccount);
        return new WithdrawMoney.Response.Success(newAccount.MapToDto());
    }

    public DepositMoney.Response DepositMoney(DepositMoney.Request request)
    {
        if (request.Amount < 0)
            return new DepositMoney.Response.Failure("Deposit amount cannot be negative");

        var sessionId = new SessionId(request.SessionId);
        var money = new Money(request.Amount);

        UserSession? userSession = _context.UserSessions
            .Query(SessionQuery.Build(builder => builder.WithSessionId(sessionId)))
            .SingleOrDefault();
        if (userSession is null)
            return new DepositMoney.Response.Failure("Session not found");

        Account? account = _context.Accounts
            .Query(AccountQuery.Build(builder => builder.WithAccountId(userSession.AccountId)))
            .SingleOrDefault();
        if (account is null)
            return new DepositMoney.Response.Failure("Account not found");

        ArchiveOperation("deposit-money", DateTimeOffset.Now, account.Id, sessionId);

        var newAccount = new Account(account.Id, account.PinCode, account.Balance.IncreaseBy(money));
        _context.Accounts.Update(newAccount);
        return new DepositMoney.Response.Success(newAccount.MapToDto());
    }

    public OperationHistory.Response OperationHistory(OperationHistory.Request request)
    {
        var sessionId = new SessionId(request.SessionId);

        UserSession? userSession = _context.UserSessions
            .Query(SessionQuery.Build(builder => builder.WithSessionId(sessionId)))
            .SingleOrDefault();
        if (userSession is null)
            return new OperationHistory.Response.Failure("Session not found");

        IEnumerable<OperationRecordDto> records = _context.Operations
            .Query(OperationQuery.Build(builder => builder.WithAccountId(userSession.AccountId)))
            .Select((record, i) => record.MapToDto());
        return new OperationHistory.Response.Success(new HistoryDto(records));
    }

    private void ArchiveOperation(string operationType, DateTimeOffset date, AccountId accountId, SessionId sessionId)
    {
        var operationRecord = new OperationRecord(operationType, date, accountId, sessionId);
        _context.Operations.Add(operationRecord);
    }
}