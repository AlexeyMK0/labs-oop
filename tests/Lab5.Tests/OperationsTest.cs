using Lab5.Application.Contracts.Accounts.Operations;
using Lab5.Application.Interfaces.Persistence;
using Lab5.Application.Interfaces.Persistence.Queries;
using Lab5.Application.Interfaces.Persistence.Repositories;
using Lab5.Application.Services;
using Lab5.Domain.Accounts;
using Lab5.Domain.Sessions;
using Lab5.Domain.ValueObjects;
using Lab5.Infrastructure.Persistence;
using Lab5.Infrastructure.Persistence.Config;
using Microsoft.Extensions.Options;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab5.Tests;

public class OperationsTest
{
    private const string SystemPassword = "123456";
    private static readonly SessionId UserGuid = new SessionId(Guid.NewGuid());
    private static readonly AccountId UserId = new AccountId(0);
    private static readonly PinCode PinCode = new PinCode("1234");

    [Fact]
    public void DefaultValues_DepositSum_AccountUpdated()
    {
        // Arrange
        const decimal depositAmount = 200;
        IOptions<PersistenceOptions> options = Options.Create(new PersistenceOptions(SystemPassword));
        IAccountRepository accountRepository = Substitute.For<IAccountRepository>();
        IAdminSessionRepository adminSessionRepository = Substitute.For<IAdminSessionRepository>();
        IUserSessionRepository userSessionRepository = Substitute.For<IUserSessionRepository>();
        IOperationRepository operationRepository = Substitute.For<IOperationRepository>();
        userSessionRepository.Query(Arg.Any<SessionQuery>()).Returns([new UserSession(UserGuid, UserId)]);
        accountRepository.Query(Arg.Any<AccountQuery>()).Returns([new Account(UserId, PinCode, Money.Zero)]);
        IPersistenceContext persistenceContext = new PersistenceContext(
            accountRepository,
            adminSessionRepository,
            userSessionRepository,
            operationRepository,
            options);
        var accountService = new AccountService(persistenceContext);

        // Act
        DepositMoney.Response response =
            accountService.DepositMoney(new DepositMoney.Request(depositAmount, UserGuid.Value));

        // Assert
        Assert.IsType<DepositMoney.Response.Success>(response);
        accountRepository.Received().Update(Arg.Is<Account>(a => a.Balance.Value == depositAmount));
    }

    [Fact]
    public void DefaultValues_WithdrawSum_AccountUpdated()
    {
        // Arrange
        const decimal depositAmount = 200;
        const decimal withdrawAmount = 100;
        IOptions<PersistenceOptions> options = Options.Create(new PersistenceOptions(SystemPassword));
        IAccountRepository accountRepository = Substitute.For<IAccountRepository>();
        IAdminSessionRepository adminSessionRepository = Substitute.For<IAdminSessionRepository>();
        IUserSessionRepository userSessionRepository = Substitute.For<IUserSessionRepository>();
        IOperationRepository operationRepository = Substitute.For<IOperationRepository>();
        userSessionRepository.Query(Arg.Any<SessionQuery>()).Returns([new UserSession(UserGuid, UserId)]);
        accountRepository.Query(Arg.Any<AccountQuery>())
            .Returns([new Account(UserId, PinCode, new Money(depositAmount))]);
        IPersistenceContext persistenceContext = new PersistenceContext(
            accountRepository,
            adminSessionRepository,
            userSessionRepository,
            operationRepository,
            options);
        var accountService = new AccountService(persistenceContext);

        // Act
        WithdrawMoney.Response response =
            accountService.WithdrawMoney(new WithdrawMoney.Request(withdrawAmount, UserGuid.Value));

        // Assert
        Assert.IsType<WithdrawMoney.Response.Success>(response);
        accountRepository.Received()
            .Update(Arg.Is<Account>(a => a.Balance.Value == depositAmount - withdrawAmount));
    }

    [Fact]
    public void DefaultValue_WithdrawMoreThanHave_Failure()
    {
        // Arrange
        const decimal withdrawAmount = 100;
        IOptions<PersistenceOptions> options = Options.Create(new PersistenceOptions(SystemPassword));
        IAccountRepository accountRepository = Substitute.For<IAccountRepository>();
        IAdminSessionRepository adminSessionRepository = Substitute.For<IAdminSessionRepository>();
        IUserSessionRepository userSessionRepository = Substitute.For<IUserSessionRepository>();
        IOperationRepository operationRepository = Substitute.For<IOperationRepository>();
        userSessionRepository.Query(Arg.Any<SessionQuery>()).Returns([new UserSession(UserGuid, UserId)]);
        accountRepository.Query(Arg.Any<AccountQuery>())
            .Returns([new Account(UserId, PinCode, Money.Zero)]);
        IPersistenceContext persistenceContext = new PersistenceContext(
            accountRepository,
            adminSessionRepository,
            userSessionRepository,
            operationRepository,
            options);
        var accountService = new AccountService(persistenceContext);

        // Act
        WithdrawMoney.Response response =
            accountService.WithdrawMoney(new WithdrawMoney.Request(withdrawAmount, UserGuid.Value));

        // Assert
        accountRepository.DidNotReceiveWithAnyArgs().Update(Arg.Any<Account>());
        Assert.IsType<WithdrawMoney.Response.Failure>(response);
    }
}