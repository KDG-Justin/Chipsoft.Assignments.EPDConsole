using Chipsoft.Assignments.EPDConsole.BL.Domain;

namespace Chipsoft.Assignments.EPDConsole.BL
{
    public class PatientManager : IPatientManager
    {
        private readonly IUnitOfWork _uow;

        public PatientManager(IUnitOfWork uow)
        {
            _uow = uow; 
        }

        
        public Patient AddPatient(string firstName, string lastName, Gender gender, DateTime dateOfBirth, string iban, string address)
        {
            try
            {
                Patient newPatient = new Patient(firstName, lastName, gender, dateOfBirth, iban, address);

                _uow.patientRepo.CreatePatient(newPatient);
                _uow.Save(); 
                return newPatient; 

            }catch (ArgumentException ex)
            {
                throw new DomainException(ex.Message);
            }

        }


        public void RemovePatient(int patientId)
        {
            _uow.patientRepo.DeletePatient(patientId); 
            _uow.Save();
        }

        public IEnumerable<Patient> GetAllPatients()
        {
            return _uow.patientRepo.ReadAllPatients(); 
        }

        public Patient GetPatient(int patientId)
        {
            try
            {
                return _uow.patientRepo.ReadPatient(patientId); 

            }catch (InvalidOperationException ex)
            {
                throw new DomainException(ex.Message);
            }
        }
    }
}