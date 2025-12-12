using Microsoft.EntityFrameworkCore;
using MyTodoList.DAL.Entities.Columns;
using MyTodoList.DAL.Entities.Labels;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyTodoList.DAL.Entities.Jobs;

[Table("jobs", Schema = "job")]
[Index(nameof(ColumnId), nameof(Position))]
public class Job
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }
    public int Position { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public int ColumnId { get; set; }
    public Column? Column { get; set; }

    public List<JobLabel> JobLabels { get; set; } = new();
}
