using System.ComponentModel.DataAnnotations;

namespace EntityFrameWork.AssignmentModel;

public class InstructorDataAnnotation
{
    public int Id { get; set; }
    [Range(10,30)]
    public string Name { get; set; }
    [Required]
    public string Address { get; set; }
    public string HourRate { get; set; }
    [DeniedValues(10000)]
    [Required]
    public int Bonus { get; set; }
    public int Salary { get; set; }
    public int Dept_Id { get; set; }
}