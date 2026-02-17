using Chipsoft.Assignments.EPDConsole.BL.Domain;


public interface IAppointmentManager
{
    public Appointment AddAppointment(int physicianId, int patientId, string room, DateTime date, int durationInHours);
    public IEnumerable<Appointment> GetAllAppointments(); 
    public List<Appointment> GetAppointmentsOfPatientByPatientId(int patientId); 
    public List<Appointment> GetAppointmentsOfPhysicianByPhysicianId(int physicianId); 
}