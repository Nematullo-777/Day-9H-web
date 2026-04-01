
var students = new List<Student>
{
    new Student { StudentId = 1, Name = "Alice", DateOfBirth = new DateTime(2000, 5, 15) },
    new Student { StudentId = 2, Name = "Bob", DateOfBirth = new DateTime(1999, 8, 25) },
    new Student { StudentId = 3, Name = "Charlie", DateOfBirth = new DateTime(2001, 3, 10) },
    new Student { StudentId = 4, Name = "David", DateOfBirth = new DateTime(2002, 7, 5) },
    new Student { StudentId = 5, Name = "Eva", DateOfBirth = new DateTime(1998, 11, 12) },
    new Student { StudentId = 6, Name = "Frank", DateOfBirth = new DateTime(2000, 1, 20) }
};
var courses = new List<Course>
{
    new Course { CourseId = 101, Title = "Mathematics", Credits = 4 },
    new Course { CourseId = 102, Title = "Computer Science", Credits = 3 },
    new Course { CourseId = 103, Title = "Physics", Credits = 4 }
};

var enrollments = new List<Enrollment>
{
    new Enrollment { EnrollmentId = 1, StudentId = 1, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 15) },
    new Enrollment { EnrollmentId = 2, StudentId = 1, CourseId = 102, EnrollmentDate = new DateTime(2023, 1, 20) },
    new Enrollment { EnrollmentId = 3, StudentId = 2, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 18) },
    new Enrollment { EnrollmentId = 4, StudentId = 3, CourseId = 103, EnrollmentDate = new DateTime(2023, 1, 22) },
    new Enrollment { EnrollmentId = 5, StudentId = 3, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 25) },
    new Enrollment { EnrollmentId = 6, StudentId = 3, CourseId = 102, EnrollmentDate = new DateTime(2023, 1, 30) },
    new Enrollment { EnrollmentId = 7, StudentId = 4, CourseId = 101, EnrollmentDate = new DateTime(2023, 2, 1) },
    new Enrollment { EnrollmentId = 8, StudentId = 5, CourseId = 103, EnrollmentDate = new DateTime(2023, 2, 3) }
};

var mathStudents =
    from s in students
    join e in enrollments on s.StudentId equals e.StudentId
    join c in courses on e.CourseId equals c.CourseId
    where c.Title == "Mathematics"
    select s;

var charlieCourses =
    from s in students
    join e in enrollments on s.StudentId equals e.StudentId
    join c in courses on e.CourseId equals c.CourseId
    where s.Name == "Charlie"
    select c;

var multipleCoursesStudents = enrollments
    .GroupBy(e => e.StudentId)
    .Where(g => g.Count() > 1)
    .SelectMany(g => students.Where(s => s.StudentId == g.Key));

var grouped =students.Select(s => new
    {
        Student = s,
        Age = DateTime.Now.Year - s.DateOfBirth.Year
    })
    .Join(enrollments,
        s => s.Student.StudentId,
        e => e.StudentId,
        (s, e) => new { s.Student, s.Age, e.CourseId })
    .GroupBy(x => new
    {
        AgeRange = x.Age < 20 ? "Under 20" :
                   x.Age <= 22 ? "20-22" : "23+",
        x.CourseId
    })
    .Select(g => new
    {
        g.Key.AgeRange,
        g.Key.CourseId,
        AverageAge = g.Average(x => x.Age)
    });

var filtered =
    from s in students
    join e in enrollments on s.StudentId equals e.StudentId
    join c in courses on e.CourseId equals c.CourseId
    where e.EnrollmentDate > new DateTime(2023, 1, 20)
          && c.Credits >= 4
    select new { s.Name, c.Title, e.EnrollmentDate };

var totalCredits =
    from s in students
    join e in enrollments on s.StudentId equals e.StudentId
    join c in courses on e.CourseId equals c.CourseId
    group c by s.Name into g
    select new
    {
        Student = g.Key,
        TotalCredits = g.Sum(c => c.Credits)
    };

var studentsPerCourse =
    from e in enrollments
    group e by e.CourseId into g
    join c in courses on g.Key equals c.CourseId
    select new
    {
        Course = c.Title,
        Count = g.Select(x => x.StudentId).Distinct().Count()
    };

var bobId = students.First(s => s.Name == "Bob").StudentId;
var bobCourses = enrollments
    .Where(e => e.StudentId == bobId)
    .Select(e => e.CourseId);
var notEnrolled =
    courses.Where(c => !bobCourses.Contains(c.CourseId));