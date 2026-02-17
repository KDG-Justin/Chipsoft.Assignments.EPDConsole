using Chipsoft.Assignments.EPDConsole.BL.Domain;

namespace Chipsoft.Assignments.EPDConsole.DAL.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly EPDDbContext _ctx;


        public PatientRepository(EPDDbContext ctx)
        {
            _ctx = ctx;
        }


        public void CreatePatient(Patient patient)
        {
            _ctx.Patients.Add(patient); 
        }

        public void DeletePatient(int patientId)
        {
            var patient = _ctx.Patients.Find(patientId);

            if (patient == null) return;

            _ctx.Patients.Remove(patient); 
        }

        public IEnumerable<Patient> ReadAllPatients()
        {
            return _ctx.Patients; 
        }

        public Patient ReadPatient(int patientId)
        {
            return _ctx.Patients.Find(patientId) ??
            throw new InvalidOperationException($"Patient met id {patientId} niet gevonden");
        }
    }
}