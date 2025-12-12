using FluentResults;

namespace MyTodoList.BLL.MediatR.ResultVariations;

public class NullResult<T> : Result<T>
{
    public NullResult()
        : base()
    {
    }
}
