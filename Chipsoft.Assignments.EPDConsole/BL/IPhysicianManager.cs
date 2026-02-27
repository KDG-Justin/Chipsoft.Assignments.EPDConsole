using Chipsoft.Assignments.EPDConsole.BL.Domain;

public interface IPhysicianManager : IBaseManager<Physician>
{
    public Physician AddPhysician(string firstName, string lastName, Gender gender, DateTime dateOfBirth, string specialty);
}