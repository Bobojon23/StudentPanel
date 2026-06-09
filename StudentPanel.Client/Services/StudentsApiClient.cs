using System.Net.Http.Json;
using StudentPanel.Client.Models;

namespace StudentPanel.Client.Services;

public class StudentsApiClient
{
    private readonly HttpClient _http;
    public StudentsApiClient(HttpClient http) { _http = http; }
    public Task<List<StudentDto>?> GetStudentsAsync() => _http.GetFromJsonAsync<List<StudentDto>>("api/students");
    public Task<StudentDto?> GetStudentAsync(int id) => _http.GetFromJsonAsync<StudentDto>($"api/students/{id}");
    public Task<List<StudentCourseDto>?> GetStudentCoursesAsync(int id) => _http.GetFromJsonAsync<List<StudentCourseDto>>($"api/students/{id}/courses");
    public Task<List<CourseDto>?> GetCoursesAsync() => _http.GetFromJsonAsync<List<CourseDto>>("api/courses");
    public Task<HttpResponseMessage> CreateStudentAsync(StudentDto dto) => _http.PostAsJsonAsync("api/students", dto);
    public Task<HttpResponseMessage> AssignCourseAsync(int studentId, int courseId) => _http.PostAsJsonAsync($"api/students/{studentId}/courses", new { courseId });
}
