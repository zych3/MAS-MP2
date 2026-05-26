namespace MP2;

public record Enrollment(
    Student Student,
    Course Course,
    DateTime EnrollmentDate,
    double? Grade
);