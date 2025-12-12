using MyTodoList.DAL.Entities.Columns;
using MyTodoList.DAL.Persistence;
using MyTodoList.DAL.Repositories.Interfaces.Columns;
using MyTodoList.DAL.Repositories.Realizations.Base;

namespace MyTodoList.DAL.Repositories.Realizations.Columns;

public class ColumnRepository : RepositoryBase<Column>, IColumnRepository
{
    public ColumnRepository(MyTodoListDbContext myTodoListDbContext)
        : base(myTodoListDbContext)
    {
    }
}