using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EntityFrameWork.AssignmentModel;

public class StudentDataAnnotation
{
    public int Id { get; set; }
    [MaxLength(30)]
    [MinLength(10)]
    [Column(TypeName = "varchar")]
    [Required]
    public string Fname { get; set; }
    [MaxLength(30)]
    [MinLength(10)]
    [Column(TypeName = "varchar")]
    [Required]
    public string LName  { get; set; }
    
    public string Address { get; set; }
    [Range(18,60)]
    public int Age { get; set; }
    public int DepId { get; set; }
}