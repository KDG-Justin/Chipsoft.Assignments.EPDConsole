using Chipsoft.Assignments.EPDConsole.BL.Domain;

public interface IPhysicianManager
{
    public Physician AddPhysician(string firstName, string lastName, Gender gender, DateTime dateOfBirth, string specialty);
    public void RemovePhysician(int physicianId); 
    public IEnumerable<Physician> GetAllPhysicians(); 
    public Physician GetPhysician(int physicianId); 
}