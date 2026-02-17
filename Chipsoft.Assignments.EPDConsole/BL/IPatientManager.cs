using Chipsoft.Assignments.EPDConsole.BL.Domain;

public interface IPatientManager
{
    public Patient AddPatient(string firstName, string lastName, Gender gender, DateTime dateOfBirth, string iban, string address);
    public void RemovePatient(int patientId); 
    public IEnumerable<Patient> GetAllPatients(); 
    public Patient GetPatient(int patientId); 
}