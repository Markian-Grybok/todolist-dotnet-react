using MyTodoList.DAL.Entities.Jobs;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyTodoList.DAL.Entities.Labels;

[Table("labels", Schema = "label")]
public class Label
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public string Name { get; set; }
    public string? Color { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<JobLabel> JobLabels { get; set; } = new();
}