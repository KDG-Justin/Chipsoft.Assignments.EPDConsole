using Chipsoft.Assignments.EPDConsole.BL.Domain;

namespace Chipsoft.Assignments.EPDConsole.BL
{
    public class PatientManager : BaseManager<Patient>, IPatientManager
    {

        public PatientManager(IPatientRepository repo) : base(repo)
        {
          
        }

       private static void ValidatePatient(string firstName, string lastName, DateTime dateOfBirth, string iban, string address)
       {
        if (string.IsNullOrWhiteSpace(firstName)) throw new DomainException("Voornaam is verplicht");
        if (string.IsNullOrWhiteSpace(lastName)) throw new DomainException("Achternaam is verplicht");
        if (dateOfBirth > DateTime.Today) throw new DomainException("Geboortedatum mag niet in de toekomst liggen");
        if (string.IsNullOrWhiteSpace(iban)) throw new DomainException("Iban is verplicht");
        if (string.IsNullOrWhiteSpace(address)) throw new DomainException("Adres is verplicht");
        }

        
        public Patient AddPatient(string firstName, string lastName, Gender gender, DateTime dateOfBirth, string iban, string address)
        {
            ValidatePatient(firstName, lastName, dateOfBirth, iban, address); 
            Patient newPatient = new Patient(firstName, lastName, gender, dateOfBirth, iban, address);

            _repo.Create(newPatient);
            return newPatient; 
        }

    }
}