using Itmo.ObjectOrientedProgramming.Lab2.Addressee;
using Itmo.ObjectOrientedProgramming.Lab2.Logger;
using Itmo.ObjectOrientedProgramming.Lab2.MessageArchiver;
using Itmo.ObjectOrientedProgramming.Lab2.MessageFormatter;
using Itmo.ObjectOrientedProgramming.Lab2.MessageModel;
using Itmo.ObjectOrientedProgramming.Lab2.MessageTesters;
using Itmo.ObjectOrientedProgramming.Lab2.UserModels;
using NSubstitute;
using Xunit;
using Message = Itmo.ObjectOrientedProgramming.Lab2.MessageModel.Message;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests;

public class ReferenceTests
{
    [Fact]
    public void MessageUser_UserGetsMessage_MessageIsUnread()
    {
        // Arrange
        var msg = new Message("header", "body", ImportanceLevel.EverydayMessage);
        var user = new User();

        // Act
        user.ReceiveMessage(msg);

        // Assert
        Assert.Equal(user.FindMessageStatus(msg), MessageStatus.Unread);
    }

    [Fact]
    public void MessageUser_UserGetsAndReadsMessage_MessageIsRead()
    {
        // Arrange
        var msg = new Message("header", "body", ImportanceLevel.EverydayMessage);
        var user = new User();

        // Act
        user.ReceiveMessage(msg);

        // Assert
        MessageReadResult readResult = user.MarkMessageAsRead(msg);
        Assert.IsType<MessageReadResult.Success>(readResult);
        Assert.Equal(user.FindMessageStatus(msg), MessageStatus.Read);
    }

    [Fact]
    public void MessageUser_UserGetsMessageReadsTwice_ErrorIsReturned()
    {
        // Arrange
        var msg = new Message("header", "body", ImportanceLevel.EverydayMessage);
        var user = new User();

        // Act
        user.ReceiveMessage(msg);
        user.MarkMessageAsRead(msg);

        // Assert
        MessageReadResult readResult = user.MarkMessageAsRead(msg);
        Assert.IsType<MessageReadResult.MessageIsAlreadyRead>(readResult);
    }

    [Fact]
    public void FilterAddresseeImportanceLevelTester_SendUnimportantMessage_MessageNotReceived()
    {
        // Arrange
        var msg = new Message("header", "body", ImportanceLevel.EverydayMessage);
        IAddressee mockAddressee = Substitute.For<IAddressee>();
        var filterAddressee = new MessageFilterAddresseeProxy(
            new MessageImportanceLevelChecker(ImportanceLevel.Low),
            mockAddressee);

        // Act
        filterAddressee.ReceiveMessage(msg);

        // Assert
        mockAddressee.DidNotReceive().ReceiveMessage(msg);
    }

    [Fact]
    public void AddresseeLogging_SendMessage_LoggerIsCalled()
    {
        // Arrange
        var msg = new Message("header", "body", ImportanceLevel.EverydayMessage);
        IAddressee mockAddressee = Substitute.For<IAddressee>();
        ILogger mockLogger = Substitute.For<ILogger>();
        var loggingAddressee = new AddresseeLoggingDecorator(mockAddressee, mockLogger);

        // Act
        loggingAddressee.ReceiveMessage(msg);

        // Assert
        mockLogger.ReceivedWithAnyArgs(1).Log("any args");
    }

    [Fact]
    public void FormatingArchiver_ArchiveMessage_FormatIsCalled()
    {
        // Arrange
        var msg = new Message("header", "body", ImportanceLevel.EverydayMessage);
        IMessageFormatter mockFormatter = Substitute.For<IMessageFormatter>();
        var archiver = new FormattingArchiver(mockFormatter);

        // Act
        archiver.Archive(msg);

        // Assert
        mockFormatter.ReceivedWithAnyArgs(1).Format(msg.Header, msg.Body);
    }

    [Fact]
    public void TwoImportanceLevelFilterAddresseeWithSameUser_SendMessage_UserGotOneMessage()
    {
        // Arrange
        var msg = new Message("header", "body", ImportanceLevel.Medium);
        IAddressee mockAddressee = Substitute.For<IAddressee>();
        var filterAddresseeLow = new MessageFilterAddresseeProxy(
            new MessageImportanceLevelChecker(ImportanceLevel.Low),
            mockAddressee);
        var filterAddresseeHigh = new MessageFilterAddresseeProxy(
            new MessageImportanceLevelChecker(ImportanceLevel.High),
            mockAddressee);

        // Act
        filterAddresseeLow.ReceiveMessage(msg);
        filterAddresseeHigh.ReceiveMessage(msg);

        // Assert
        mockAddressee.ReceivedWithAnyArgs(1).ReceiveMessage(msg);
    }
}