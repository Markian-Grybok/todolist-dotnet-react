namespace MyTodoList.BLL.DTO.Labels;

public class LabelDTO
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Color { get; set; }
    public DateTime CreatedAt { get; set; }
}
