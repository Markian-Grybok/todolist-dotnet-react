using System.Reflection;

namespace MyTodoList.BLL;

public static class ApplicationAssembly
{
    public static readonly Assembly Assembly = typeof(ApplicationAssembly).Assembly;
}
