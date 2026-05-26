namespace MP2;

public partial class Course
{
    public string Name { get; set; } = string.Empty;

    public Lecturer? Lecturer
    {
        get;
        set
        {
            if (field == value)
            {
                return;
            }

            var old = field;
            field = value;
            old?.Courses.Remove(this);
            value?.AddCourse(this);
        }
    } 
    public readonly HashSet<Enrollment> Enrollments = [];
    public readonly List<ILecture> Lectures  = [];

    public void EnrollStudent(Student student)
    {
        if (Enrollments.Any(r => r.Student == student
                                 && DateTime.Now - r.EnrollmentDate < TimeSpan.FromDays(365)))
        {
            return;
        }

        var enrollment = new Enrollment(student, this, DateTime.Now, null);
        Enrollments.Add(enrollment);
        student.Enrollments.Add(enrollment); 
    }

    public void AddLecture(string topic)
    {
        var lecture = Lecture.Create(topic, this);
        Lectures.Add(lecture);
    }
}


