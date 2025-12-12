using System.ComponentModel.DataAnnotations;

namespace MyTodoList.BLL.DTO.Columns;

public class CreateColumnDTO
{
    [Required(ErrorMessage = "Column name is required")]
    [MaxLength(255, ErrorMessage = "Column name cannot be longer than 255 characters")]
    public string Name { get; set; }
}
