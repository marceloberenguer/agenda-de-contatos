namespace Agenda.Domain.Exceptions;

public class BusinessException : Exception
{
    public string Field { get; }

    public BusinessException(string message, string field = "") : base(message)
    {
        Field = field;
    }
}
