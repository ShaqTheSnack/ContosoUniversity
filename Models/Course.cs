namespace ContosoUniversity.Models;

public class Course
{
    // Use a non-identity key to mirror the tutorial
    public int CourseID { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Credits { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}