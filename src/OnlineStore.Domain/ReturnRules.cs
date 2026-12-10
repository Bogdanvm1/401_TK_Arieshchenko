namespace OnlineStore.Domain;

public enum ReturnStatus
{
    Pending,
    Approved,
    Rejected
}

public static class ReturnRules
{
    public static void ValidateItem(
        string productName, int quantity, string reason)
    {
        if (string.IsNullOrWhiteSpace(productName))
            throw new ArgumentException("Product name is required.");

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Reason is required.");
    }

    public static ReturnStatus Approve(
        ReturnStatus status, int itemCount)
    {
        if (status != ReturnStatus.Pending)
            throw new InvalidOperationException("Return is finalized.");

        if (itemCount <= 0)
            throw new InvalidOperationException("Return has no items.");

        return ReturnStatus.Approved;
    }

    public static ReturnStatus Reject(ReturnStatus status)
    {
        if (status != ReturnStatus.Pending)
            throw new InvalidOperationException("Return is finalized.");

        return ReturnStatus.Rejected;
    }
}
