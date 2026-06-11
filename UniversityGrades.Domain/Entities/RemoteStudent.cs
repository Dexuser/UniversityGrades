namespace UniversityGrades.Domain.Entities;

public class RemoteStudent : Student
{
    public RemoteStudent(string id, string name) : base(id, name) { }

    public override string Display()
    {
        return $"[Distancia] {base.Display()}";
    }
}
