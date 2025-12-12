using MyTodoList.DAL.Entities.Jobs;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyTodoList.DAL.Entities.Labels;

[Table("JobLabels", Schema = "job")]
public class JobLabel
{
    public int JobId { get; set; }
    public int LabelId { get; set; }

    public Label? Label { get; set; }
    public Job? Job { get; set; }
}
