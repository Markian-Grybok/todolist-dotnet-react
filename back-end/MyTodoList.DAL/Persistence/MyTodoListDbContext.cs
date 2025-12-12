using Microsoft.EntityFrameworkCore;
using MyTodoList.DAL.Entities.Columns;
using MyTodoList.DAL.Entities.Labels;
using MyTodoList.DAL.Entities.Jobs;

namespace MyTodoList.DAL.Persistence;

public class MyTodoListDbContext : DbContext
{
    public DbSet<Column> Columns { get; set; }
    public DbSet<Label> Labels { get; set; }
    public DbSet<Job> Jobs { get; set; }
    public DbSet<JobLabel> JobLabels { get; set; }

    public MyTodoListDbContext()
    {
    }

    public MyTodoListDbContext(DbContextOptions<MyTodoListDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<JobLabel>()
            .HasKey(jl => new { jl.JobId, jl.LabelId });

        modelBuilder.Entity<JobLabel>()
            .HasOne(jl => jl.Job)
            .WithMany(j => j.JobLabels)
            .HasForeignKey(jl => jl.JobId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<JobLabel>()
            .HasOne(jl => jl.Label)
            .WithMany(l => l.JobLabels)
            .HasForeignKey(jl => jl.LabelId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<JobLabel>()
            .HasIndex(jl => new { jl.JobId, jl.LabelId })
            .IsUnique();
    }

}
