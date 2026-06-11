namespace UniversityGrades.Domain.Entities;

public class StudentGroup
{
    private readonly List<Student> _students = new();

    public string Name { get; }

    public IReadOnlyCollection<Student> Students => _students;

    public StudentGroup(string name)
    {
        Name = name;
    }

    public void AddStudent(Student student)
    {
        _students.Add(student);
    }

    public double ApprovedPercentage()
    {
        if (_students.Count == 0) return 0;

        var approved = _students.Count(s => s.CalculateFinalGrade() >= 70);

        return (double)approved / _students.Count * 100;
    }
}
