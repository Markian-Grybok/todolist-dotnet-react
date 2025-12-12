using MyTodoList.BLL.DTO.Labels;
using System.ComponentModel.DataAnnotations;

namespace MyTodoList.BLL.DTO.Jobs;

public class CreateJobDTO
{
    [Required(ErrorMessage = "Job name is required")]
    [MaxLength(255, ErrorMessage = "The name cannot be longer than 255 characters")]
    public string Title { get; set; }

    [MaxLength(1000, ErrorMessage = "Description cannot be longer than 1000 characters")]
    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }

    [Required(ErrorMessage = "ColumnId is required")]
    public int ColumnId { get; set; }

    public List<int>? LabelIds { get; set; } = new();
}
