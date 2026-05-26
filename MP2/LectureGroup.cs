namespace MP2;

public class LectureGroup
{
    public string GroupName { get; set; }
    public readonly Dictionary<string, Student> Students = [];
    
    public void AddStudent(Student student)
    {
        if (Students.TryAdd(student.IndexNumber, student))
        {
            student.AddToGroup(this);
        }
    }

    public void RemoveStudent(Student student)
    {
        if (Students.Remove(student.IndexNumber))
        {
            student.RemoveFromGroup(this);
        }
    }
}