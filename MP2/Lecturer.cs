namespace MP2;

public class Lecturer : Person
{
    public HashSet<Course> Courses { get; set; } = [];

    public void AddCourse(Course newCourse)
    {
        if (Courses.Add(newCourse))
        {
            newCourse.Lecturer = this;
        }
    }
}