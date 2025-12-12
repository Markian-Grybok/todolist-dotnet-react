using MyTodoList.BLL.DTO.Labels;

namespace MyTodoList.BLL.DTO.Jobs;

public class JobDTO
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }
    public int Position { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public int ColumnId { get; set; }

    public List<LabelDTO>? Labels { get; set; } = new();
}
