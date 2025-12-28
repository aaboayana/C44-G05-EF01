using System.ComponentModel.DataAnnotations;

namespace EntityFrameWork.AssignmentModel;

public class Instructor
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }
    public string HourRate { get; set; }
    public int Bonus { get; set; }
    public int Salary { get; set; }
    public int Dept_Id { get; set; }
}