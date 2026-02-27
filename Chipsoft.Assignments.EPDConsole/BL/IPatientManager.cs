using Chipsoft.Assignments.EPDConsole.BL.Domain;

public interface IPatientManager : IBaseManager<Patient>
{
    public Patient AddPatient(string firstName, string lastName, Gender gender, DateTime dateOfBirth, string iban, string address);
}