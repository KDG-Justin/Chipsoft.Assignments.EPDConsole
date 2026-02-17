


public interface IUnitOfWork : IDisposable
{
    IPatientRepository patientRepo { get; }
    IPhysicianRepository physicianRepo { get; }
    IAppointmentRepository appointmentRepo { get; }


    int Save();
}