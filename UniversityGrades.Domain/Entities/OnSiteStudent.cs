namespace UniversityGrades.Domain.Entities;

public class OnSiteStudent : Student
{
    public OnSiteStudent(string id, string name) : base(id, name) { }

    public override string Display()
    {
        return $"[Presencial] {base.Display()}";
    }
}
