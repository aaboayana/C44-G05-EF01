using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EntityFrameWork.AssignmentModel;

public class Course_InstDataAnnotation
{
    public int InstId { get; set; }
    [Required]
    public int CourseId { get; set; }
    [Column(TypeName = "varchar")]
    public string Evalute { get; set; }
}