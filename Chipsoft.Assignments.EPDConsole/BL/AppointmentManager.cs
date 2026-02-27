using Chipsoft.Assignments.EPDConsole.BL.Domain;


namespace Chipsoft.Assignments.EPDConsole.BL
{
    public class AppointmentManager : IAppointmentManager
    {
        private readonly IAppointmentRepository _repo;
        private readonly IPatientRepository _patientRepo; 
        private readonly IPhysicianRepository _physicianRepo; 

        public AppointmentManager(IAppointmentRepository repo, IPatientRepository patientRepo, IPhysicianRepository physicianRepo)
        {
            _repo = repo; 
            _patientRepo = patientRepo; 
            _physicianRepo = physicianRepo; 
        }


        public Appointment AddAppointment(int physicianId, int patientId, string room, DateTime date, int durationInMinutes)
        {
            try
            {
                if (durationInMinutes <= 0) throw new ArgumentException("Duur moet groter zijn dan 0", nameof(durationInMinutes));
                Physician physician = _physicianRepo.Read(physicianId); 
                Patient patient = _patientRepo.Read(patientId); 
                Appointment newAppointment = new Appointment(physician, patient, room, date, durationInMinutes); 

                _repo.CreateAppointment(newAppointment);  
                return newAppointment;

            }catch (ArgumentException ex)
            {
                throw new DomainException(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                throw new DomainException(ex.Message);
            }
        }



        public IEnumerable<Appointment> GetAllAppointments()
        {
            return _repo.ReadAllAppointments(); 
        }
        public List<Appointment> GetAppointmentsOfPatientByPatientId(int patientId)
        {
            return _repo.ReadAppointmentsOfPatientByPatientId(patientId); 
        }
        public List<Appointment> GetAppointmentsOfPhysicianByPhysicianId(int physicianId)
        {
            return _repo.ReadAppointmentsOfPhysicianByPhysicianId(physicianId); 
        } 
    }
}