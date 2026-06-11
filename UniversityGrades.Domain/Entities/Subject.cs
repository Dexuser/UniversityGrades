namespace UniversityGrades.Domain.Entities;

public class Subject
{
    private readonly List<StudentGroup> _groups = new();

    public string Name { get; }

    public IReadOnlyCollection<StudentGroup> Groups => _groups;

    public Subject(string name)
    {
        Name = name;
    }

    public void AddGroup(StudentGroup group)
    {
        _groups.Add(group);
    }
}
