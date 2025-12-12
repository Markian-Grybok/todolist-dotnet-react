using System;
using System.ComponentModel.DataAnnotations;

namespace MyTodoList.BLL.DTO.Jobs;

public class UpdateJobDTO
{
    [Required(ErrorMessage = "ID is required")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [MaxLength(255, ErrorMessage = "Назва не може бути довшою за 255 символів")]
    public string Title { get; set; }

    [MaxLength(1000, ErrorMessage = "Description cannot be longer than 1000 characters")]
    public string? Description { get; set; }

    public int? Position { get; set; }

    public DateTime? DueDate { get; set; }

    [Required(ErrorMessage = "Column is required")]
    public int ColumnId { get; set; }

    public List<int>? LabelIds { get; set; } = new();
}
