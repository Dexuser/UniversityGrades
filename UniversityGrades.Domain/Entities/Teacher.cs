namespace UniversityGrades.Domain.Entities;

public class Teacher
{
    private readonly List<Subject> _subjects = new();

    public string Name { get; }

    public IReadOnlyCollection<Subject> Subjects => _subjects;

    public Teacher(string name)
    {
        Name = name;
    }

    public void AddSubject(Subject subject)
    {
        _subjects.Add(subject);
    }
}
