using System.ComponentModel.DataAnnotations;

namespace EntityFrameWork.AssignmentModel;

public class DepartmentDataAnnotation
{
    public int Id { get; set; }
    [Range(10,30)]
    public string? Fname { get; set; }
    [DataType(DataType.Date)]
    public DateOnly HiringDate   { get; set; }
    public int Ins_Id { get; set; }
}