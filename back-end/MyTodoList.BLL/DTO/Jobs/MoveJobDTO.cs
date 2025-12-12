using System.ComponentModel.DataAnnotations;

namespace MyTodoList.BLL.DTO.Jobs;

public class MoveJobDTO
{
    [Required(ErrorMessage = "Job ID is required")]
    public int JobId { get; set; }

    [Required(ErrorMessage = "Target Column ID is required")]
    public int TargetColumnId { get; set; }

    [Required(ErrorMessage = "Target Position is required")]
    [Range(0, int.MaxValue, ErrorMessage = "Position has to be >= 0")]
    public int TargetPosition { get; set; }
}
