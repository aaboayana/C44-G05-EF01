using System.ComponentModel.DataAnnotations;

namespace EntityFrameWork.AssignmentModel;

public class TopicDataAnnotation
{
    public int Id { get; set; }
    [MinLength(10)]
    [MaxLength(40)]
    public string? Name { get; set; }
}