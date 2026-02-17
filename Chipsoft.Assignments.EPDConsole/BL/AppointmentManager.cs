using System.ComponentModel;
using Chipsoft.Assignments.EPDConsole.BL.Domain;


namespace Chipsoft.Assignments.EPDConsole.BL
{
    public class AppointmentManager : IAppointmentManager
    {
        private readonly IUnitOfWork _uow;

        public AppointmentManager(IUnitOfWork uow)
        {
            _uow = uow; 
        }


        public Appointment AddAppointment(int physicianId, int patientId, string room, DateTime date, int durationInHours)
        {
            try
            {
                Physician physician = _uow.physicianRepo.ReadPhysician(physicianId); 
                Patient patient = _uow.patientRepo.ReadPatient(patientId); 
                Appointment newAppointment = new Appointment(physician, patient, room, date, durationInHours); 

                _uow.appointmentRepo.CreateAppointment(newAppointment); 
                _uow.Save(); 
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
            return _uow.appointmentRepo.ReadAllAppointments(); 
        }
        public List<Appointment> GetAppointmentsOfPatientByPatientId(int patientId)
        {
            return _uow.appointmentRepo.ReadAppointmentsOfPatientByPatientId(patientId); 
        }
        public List<Appointment> GetAppointmentsOfPhysicianByPhysicianId(int physicianId)
        {
            return _uow.appointmentRepo.ReadAppointmentsOfPhysicianByPhysicianId(physicianId); 
        } 
    }
}