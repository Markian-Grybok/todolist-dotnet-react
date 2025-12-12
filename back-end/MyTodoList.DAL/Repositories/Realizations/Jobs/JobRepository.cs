using MyTodoList.DAL.Entities.Jobs;
using MyTodoList.DAL.Persistence;
using MyTodoList.DAL.Repositories.Interfaces.Jobs;
using MyTodoList.DAL.Repositories.Realizations.Base;

namespace MyTodoList.DAL.Repositories.Realizations.Jobs;

public class JobRepository : RepositoryBase<Job>, IJobRepository
{
    public JobRepository(MyTodoListDbContext myTodoListDbContext)
        : base(myTodoListDbContext)
    {
    }
}
