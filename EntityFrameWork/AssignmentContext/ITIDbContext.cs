using EntityFrameWork.AssignmentModel;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameWork.AssignmentContext;

public class ITIDbContext:DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost;Database=ITIProject;User Id=SA;Password=Mohamed.faisal8114;TrustServerCertificate=True;");
    }
    
    public DbSet<Student> Students { get; set; }
    public DbSet<StudentDataAnnotation> StudentDataAnnotations { get; set; }
    public DbSet<Topic> Topics { get; set; }
    public DbSet<TopicDataAnnotation> TopicDataAnnotations { get; set; }
    public DbSet<Stud_Course> StudCourses { get; set; }
    public DbSet<Stud_CourseDataAnnotation> StudCourseDataAnnotations { get; set; }
    public DbSet<Instructor> Instructors { get; set; }
    public DbSet<InstructorDataAnnotation> InstructorDataAnnotations { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<DepartmentDataAnnotation> DepartmentDataAnnotations { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<CourseDataAnnotation> CourseDataAnnotations { get; set; }
    public DbSet<Course_Inst> CourseInsts { get; set; }
    public DbSet<Course_InstDataAnnotation> CourseInstDataAnnotations { get; set; }
}