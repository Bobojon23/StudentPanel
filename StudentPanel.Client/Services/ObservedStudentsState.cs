using StudentPanel.Client.Models;

namespace StudentPanel.Client.Services;

public class ObservedStudentsState
{
    private readonly List<StudentDto> _observed = new();
    public IReadOnlyList<StudentDto> ObservedStudents => _observed;
    public int Count => _observed.Count;
    public event Action? OnChange;
    public void Add(StudentDto student)
    {
        if (_observed.All(s => s.Id != student.Id))
        {
            _observed.Add(student);
            OnChange?.Invoke();
        }
    }
    public void Remove(int studentId)
    {
        var student = _observed.FirstOrDefault(s => s.Id == studentId);
        if (student is not null)
        {
            _observed.Remove(student);
            OnChange?.Invoke();
        }
    }
    public bool IsObserved(int studentId) => _observed.Any(s => s.Id == studentId);
}
