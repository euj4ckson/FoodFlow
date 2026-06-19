namespace FoodFlow.Application.Common;

public abstract class AppException : Exception
{
    protected AppException(string message) : base(message)
    {
    }
}

public sealed class NotFoundException : AppException
{
    public NotFoundException(string message) : base(message)
    {
    }
}

public sealed class BusinessRuleException : AppException
{
    public BusinessRuleException(string message) : base(message)
    {
    }
}
