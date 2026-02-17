using Chipsoft.Assignments.EPDConsole.BL.Domain;

public interface IAppointmentRepository
{
    public void CreateAppointment(Appointment appointment);
    public IEnumerable<Appointment> ReadAllAppointments(); 
    public List<Appointment> ReadAppointmentsOfPatientByPatientId(int patientId); 
    public List<Appointment> ReadAppointmentsOfPhysicianByPhysicianId(int physicianId); 
}