namespace MP2;

public class Student : Person
{
    public readonly HashSet<Enrollment> Enrollments = [];
    private static readonly HashSet<string> UsedIndices = [];
    
    public required string IndexNumber
    {
        get;
        init
        {
            if (UsedIndices.Add(value))
            {
                field = value;
            }
            else
            {
                throw new ArgumentException("This index number is already used");
            }
        }
    }

    public HashSet<LectureGroup> LectureGroups { get; } = [];

    public void AddToGroup(LectureGroup group)
    {
        if (LectureGroups.Add(group))
        {
            group.AddStudent(this);
        }
    }

    public void RemoveFromGroup(LectureGroup group)
    {
        if (LectureGroups.Remove(group))
        {
            group.Students.Remove(this.IndexNumber);
        }
    }

    public void EnrollToCourse(Course course)
    {
        course.EnrollStudent(this);
    }
}