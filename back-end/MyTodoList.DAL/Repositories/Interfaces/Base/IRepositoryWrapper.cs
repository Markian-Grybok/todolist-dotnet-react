using MyTodoList.DAL.Repositories.Interfaces.Columns;
using MyTodoList.DAL.Repositories.Interfaces.Jobs;
using MyTodoList.DAL.Repositories.Interfaces.Labels;
using System.Transactions;

namespace MyTodoList.DAL.Repositories.Interfaces.Base;

public interface IRepositoryWrapper
{
    IColumnRepository ColumnRepository { get; }
    IJobRepository JobRepository { get; }
    ILabelRepository LabelRepository { get; }
    IJobLabelRepository JobLabelRepository { get; }

    public int SaveChanges();
    public Task<int> SaveChangesAsync();
    public TransactionScope BeginTransaction();
}