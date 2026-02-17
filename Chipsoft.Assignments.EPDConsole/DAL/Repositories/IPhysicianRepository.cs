using Chipsoft.Assignments.EPDConsole.BL.Domain;

public interface IPhysicianRepository
{
    public void CreatePhysician(Physician patient);
    public void DeletePhysician(int physicianId); 
    public IEnumerable<Physician> ReadAllPhysicians(); 
    public Physician ReadPhysician(int physicianId); 
}