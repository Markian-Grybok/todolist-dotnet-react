using System.ComponentModel.DataAnnotations;

namespace MyTodoList.BLL.DTO.Labels;

public class CreateLabelDTO
{
    [Required(ErrorMessage = "Label name is required")]
    [MaxLength(100, ErrorMessage = "The name cannot be longer than 100 characters")]
    public string Name { get; set; }

    [MaxLength(7, ErrorMessage = "The color must be in HEX format (e.g. #FF0000)")]
    [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "The color must be in the format #RRGGBB")]
    public string? Color { get; set; }
}
