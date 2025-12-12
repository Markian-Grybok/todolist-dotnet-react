using MyTodoList.DAL.Entities.Labels;
using MyTodoList.DAL.Persistence;
using MyTodoList.DAL.Repositories.Interfaces.Labels;
using MyTodoList.DAL.Repositories.Realizations.Base;

namespace MyTodoList.DAL.Repositories.Realizations.Labels;

public class LabelRepository : RepositoryBase<Label>, ILabelRepository
{
    public LabelRepository(MyTodoListDbContext myTodoListDbContext)
        : base(myTodoListDbContext)
    {
    }
}
