namespace MP2;

class Program
{
    static void Main(string[] args)
    {
        TestRegular();
        TestAttribute();
        TestQualified();
        TestComposition();
    }

    static void TestRegular()
    {
        Console.WriteLine("<ASSOCIATION>");
        var lecturer = new Lecturer
        {
            Name = "John",
            Surname = "Smith",
        };
        var course = new Course
        {
            Name = "MAS",
            Lecturer = lecturer
        };
        Console.WriteLine($"{lecturer.Name}'s courses: {string.Join(",", lecturer.Courses.Select(c => c.Name))}");
        Console.WriteLine("</ASSOCIATION>\n");
    }

    static void TestAttribute()
    {
        Console.WriteLine("<ATTRIBUTE>");

        var course = new Course
        {
            Name = "MAS"
        };
        var s1 = new Student
        {
            Name = "Jacek",
            Surname = "Arbaz",
            IndexNumber = "s2137"
        };
        var s2 = new Student
        {
            Name = "Tomasz",
            Surname = "Michalowski",
            IndexNumber = "s534"
        };
        s1.EnrollToCourse(course);
        course.EnrollStudent(s2);
        Console.WriteLine($"{s2.Name} enrollments:");
        foreach (var s in s2.Enrollments)
        {
            Console.WriteLine(s.Course.Name);
        }
        Console.WriteLine($"Students enrolled in {course.Name}:");
        foreach (var s in course.Enrollments)
        {
            Console.WriteLine(s.Student.Name);
        }
        Console.WriteLine("</ATTRIBUTE>\n");
    }

    static void TestQualified()
    {
        Console.WriteLine("<QUALIFIED>");

        var s1 = new Student
        {
            Name = "Jane",
            Surname = "Doe",
            IndexNumber = "s535"
        };
        var s2 = new Student
        {
            Name = "John",
            Surname = "Pork",
            IndexNumber = "s536"
        };
        var group = new LectureGroup
        {
            GroupName = "14c",
        };
        var group2 = new LectureGroup()
        {
            GroupName = "15c",
        };
        group2.AddStudent(s2);
        group.AddStudent(s1);
        s2.AddToGroup(group);
        Console.WriteLine($"students in group {group.GroupName}");
        foreach (var kvp in group.Students)
        {
            Console.WriteLine($"{kvp.Key}: {kvp.Value.Name}");
        }
        Console.WriteLine($"{s2.Name}'s groups:");
        foreach (var g in s2.LectureGroups)
        {
            Console.WriteLine(g.GroupName);
        }
        Console.WriteLine("</QUALIFIED>\n");
    }

    static void TestComposition()
    {
        Console.WriteLine("<COMPOSITION>");

        var course = new Course
        {
            Name = "MAS"
        };
        course.AddLecture("Wprowadzenie do UML");
        course.AddLecture("Analiza ObjectPlusPlusPlus");
        foreach (var l in course.Lectures)
        {
            Console.WriteLine($"Lecture {l.Topic} in course {l.Course.Name}");
        }

        try
        {
            course.AddLecture("Wprowadzenie do UML");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Caught exception adding the same lecture twice (as expected): {e.Message}");
        }
        Console.WriteLine("</COMPOSITION>");
    }
}