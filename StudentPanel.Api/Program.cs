var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("https://localhost:7200", "http://localhost:5200")
              .AllowAnyHeader()
              .AllowAnyMethod()));

var app = builder.Build();
app.UseCors();

var students = new List<StudentDto>
{
    new(1, "S001", "Anna", "Kowalska", "anna@example.com", 3),
    new(2, "S002", "Jan", "Nowak", "jan@example.com", 5),
};

var courses = new List<CourseDto>
{
    new(1, "Mathematics", 6),
    new(2, "Programming", 5),
    new(3, "Databases", 4),
};

var studentCourses = new List<StudentCourseDto>
{
    new(1, 1, DateTime.Now, "Mathematics", 6),
};

int nextId = 3;

app.MapGet("/api/students", () => Results.Ok(students));

app.MapGet("/api/students/{id:int}", (int id) =>
{
    var student = students.FirstOrDefault(x => x.Id == id);
    return student is null ? Results.NotFound($"Student {id} not found.") : Results.Ok(student);
});

app.MapPost("/api/students", (StudentDto dto) =>
{
    var newStudent = dto with { Id = nextId++ };
    students.Add(newStudent);
    return Results.Created($"/api/students/{newStudent.Id}", newStudent);
});

app.MapGet("/api/students/{id:int}/courses", (int id) =>
    Results.Ok(studentCourses.Where(sc => sc.StudentId == id)));

app.MapPost("/api/students/{id:int}/courses", (int id, AssignRequest req) =>
{
    if (!students.Any(s => s.Id == id))
        return Results.NotFound($"Student {id} not found.");

    var course = courses.FirstOrDefault(c => c.Id == req.CourseId);
    if (course is null) return Results.BadRequest("Course not found.");

    if (studentCourses.Any(sc => sc.StudentId == id && sc.CourseId == req.CourseId))
        return Results.BadRequest("Already assigned.");

    studentCourses.Add(new(id, course.Id, DateTime.Now, course.Name, course.Ects));
    return Results.Ok();
});

app.MapGet("/api/courses", () => Results.Ok(courses));

app.Run();

record StudentDto(int Id, string IndexNumber, string FirstName, string LastName, string Email, int Semester);
record CourseDto(int Id, string Name, int Ects);
record StudentCourseDto(int StudentId, int CourseId, DateTime AssignedAt, string CourseName, int Ects);
record AssignRequest(int CourseId);
