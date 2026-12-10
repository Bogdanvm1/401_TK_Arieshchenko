using OnlineStore.Domain;
using Xunit;

namespace OnlineStore.Tests;

public class ReturnRulesTests
{
    [Fact]
    public void ValidItemIsAccepted()
    {
        var error = Record.Exception(() =>
            ReturnRules.ValidateItem("Keyboard", 1, "Defect"));

        Assert.Null(error);
    }

    [Fact]
    public void ZeroQuantityIsRejected()
    {
        Assert.Throws<ArgumentException>(() =>
            ReturnRules.ValidateItem("Keyboard", 0, "Defect"));
    }

    [Fact]
    public void PendingReturnCanBeApproved()
    {
        var result = ReturnRules.Approve(
            ReturnStatus.Pending, 2);

        Assert.Equal(ReturnStatus.Approved, result);
    }

    [Fact]
    public void EmptyReturnCannotBeApproved()
    {
        var status = ReturnStatus.Pending;

        Assert.Throws<InvalidOperationException>(() =>
        {
            status = ReturnRules.Approve(status, 0);
        });

        Assert.Equal(ReturnStatus.Pending, status);
    }

    [Fact]
    public void ApprovedReturnCannotBeRejected()
    {
        var status = ReturnStatus.Approved;

        Assert.Throws<InvalidOperationException>(() =>
        {
            status = ReturnRules.Reject(status);
        });

        Assert.Equal(ReturnStatus.Approved, status);
    }

    [Fact]
    public void PendingReturnCanBeRejected()
    {
        var result = ReturnRules.Reject(ReturnStatus.Pending);

        Assert.Equal(ReturnStatus.Rejected, result);
    }
}
