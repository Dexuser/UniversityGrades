namespace UniversityGrades.Domain.Entities;

public abstract class Student
{
    private readonly List<double> _grades = new();

    public string Id { get; }
    public string Name { get; }

    public IReadOnlyCollection<double> Grades => _grades;

    protected Student(string id, string name)
    {
        Id = id;
        Name = name;
    }

    public void AddGrade(double grade)
    {
        _grades.Add(grade);
    }

    public virtual double CalculateFinalGrade()
    {
        return _grades.Count == 0 ? 0 : _grades.Average();
    }

    public virtual string Display()
    {
        return $"{Id} - {Name}";
    }
}
