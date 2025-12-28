using System.ComponentModel.DataAnnotations;

namespace EntityFrameWork.AssignmentModel;

public class Stud_CourseDataAnnotation
{
    
    public int StudId { get; set; }
    [Required]
    public int CourseId { get; set; }
    [Range(0,100)]
    public int Grade { get; set; }
}