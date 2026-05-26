namespace MP2;

public interface ILecture
{
    string Topic { get; }
    Course Course { get; }
}

public partial class Course
{
    private class Lecture : ILecture
    {
        private static readonly HashSet<Lecture> _used = [];
        public string Topic { get; private set; }
        public Course Course { get; private set; }

        private Lecture()
        {
        }

        public static Lecture Create(string topic, Course course)
        {
            if (_used.Any(l => l.Topic == topic && l.Course == course))
            {
                throw new ArgumentException($"Course with topic {topic} already exists for course {course.Name}");
            }
            var lecture = new Lecture
            {
                Topic = topic,
                Course = course
            };
            _used.Add(lecture);
            return lecture;
        }
    }
}