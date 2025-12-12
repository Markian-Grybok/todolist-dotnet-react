using MyTodoList.DAL.Persistence;
using MyTodoList.DAL.Repositories.Interfaces.Base;
using MyTodoList.DAL.Repositories.Interfaces.Columns;
using MyTodoList.DAL.Repositories.Interfaces.Jobs;
using MyTodoList.DAL.Repositories.Interfaces.Labels;
using MyTodoList.DAL.Repositories.Realizations.Columns;
using MyTodoList.DAL.Repositories.Realizations.Jobs;
using MyTodoList.DAL.Repositories.Realizations.Labels;
using System.Transactions;

namespace MyTodoList.DAL.Repositories.Realizations.Base;

public class RepositoryWrapper : IRepositoryWrapper
{
    private MyTodoListDbContext _myTodoListDbContext;

    private IColumnRepository _columnRepository;
    private IJobRepository _jobRepository;
    private ILabelRepository _labelRepository;
    private IJobLabelRepository _jobLabelRepository;


    public IColumnRepository ColumnRepository 
    {
        get
        {
            if (_columnRepository == null)
            {
                _columnRepository = new ColumnRepository(_myTodoListDbContext);
            }
            
            return _columnRepository;
        }
    }

    public IJobRepository JobRepository
    {
        get
        {
            if (_jobRepository == null)
            {
                _jobRepository = new JobRepository(_myTodoListDbContext);
            }

            return _jobRepository;
        }
    }

    public ILabelRepository LabelRepository
    {
        get
        {
            if (_labelRepository == null)
            {
                _labelRepository = new LabelRepository(_myTodoListDbContext);
            }

            return _labelRepository;
        }
    }

    public IJobLabelRepository JobLabelRepository
    {
        get
        {
            if (_jobLabelRepository == null)
            {
                _jobLabelRepository = new JobLabelRepository(_myTodoListDbContext);
            }

            return _jobLabelRepository;
        }
    }

    public RepositoryWrapper(MyTodoListDbContext myTodoListDbContext)
    {
        _myTodoListDbContext = myTodoListDbContext;
    }

    public int SaveChanges()
    {
        return _myTodoListDbContext.SaveChanges();
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _myTodoListDbContext.SaveChangesAsync();
    }

    public TransactionScope BeginTransaction()
    {
        return new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
    }
}
