using MyTodoList.BLL.DTO.Jobs;

namespace MyTodoList.BLL.DTO.Columns;

public class ColumnDTO
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Position { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public List<JobDTO>? Jobs { get; set; } = new();
}
