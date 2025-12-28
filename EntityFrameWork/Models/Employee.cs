using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameWork.Models;

public class Employee
{ 
    
    public int Id { get; set; }
    
    [MaxLength(30)]
    [MinLength(10)]
    [StringLength(10,MinimumLength = 2)]
    [Length(2,10)]
    [Column(TypeName = "varchar")]
    
    public string? Name { get; set; }
    [DeniedValues(10000)]
    [Required]
    public decimal Salary { get; set; }
    [Range(18,60)]
    [AllowedValues(20,21,22)]
    [DeniedValues(77,57,56)]
    public int Age { get; set; }

    [EmailAddress]
    public string Email { get; set; }
    [NotMapped]
    public int Test { get; set; }
    [DataType(DataType.Password)]
    public string Password { get; set; }
}
