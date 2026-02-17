using Chipsoft.Assignments.EPDConsole.BL.Domain;

public interface IPatientRepository
{
    public void CreatePatient(Patient patient);
    public void DeletePatient(int patientId); 
    public IEnumerable<Patient> ReadAllPatients(); 
    public Patient ReadPatient(int patientId); 
}