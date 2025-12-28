namespace EntityFrameWork.AssignmentModel;

public class Department
{
    public int Id { get; set; }
    public string? Fname { get; set; }
    public DateOnly HiringDate   { get; set; }
    public int Ins_Id { get; set; }
}