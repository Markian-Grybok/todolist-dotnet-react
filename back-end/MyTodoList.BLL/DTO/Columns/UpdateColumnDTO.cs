using System.ComponentModel.DataAnnotations;

namespace MyTodoList.BLL.DTO.Columns;

public class UpdateColumnDTO
{
    [Required(ErrorMessage = "Column ID is required")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Column name is required")]
    [MaxLength(255, ErrorMessage = "Column name cannot be longer than 255 characters")]
    public string Name { get; set; }

    public int? Position { get; set; }
}
