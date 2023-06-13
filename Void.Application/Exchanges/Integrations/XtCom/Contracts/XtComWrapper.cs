namespace Void.Application.Exchanges.XtCom.Contracts;

public record XtComWrapper<T> where T : class
{
    public required T Result { get; init; }
}
