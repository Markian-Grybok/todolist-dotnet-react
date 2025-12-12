using Microsoft.EntityFrameworkCore;
using MyTodoList.DAL.Entities.Jobs;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyTodoList.DAL.Entities.Columns;

[Table("columns", Schema = "column")]
[Index(nameof(Position))]
public class Column
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public string Name { get; set; }
    public int Position { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public List<Job> Jobs { get; set; } = new();
}