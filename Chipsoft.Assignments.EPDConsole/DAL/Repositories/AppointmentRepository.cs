using Microsoft.EntityFrameworkCore;
using Chipsoft.Assignments.EPDConsole.BL.Domain;


namespace Chipsoft.Assignments.EPDConsole.DAL.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly EPDDbContext _ctx;


        public AppointmentRepository(EPDDbContext ctx)
        {
            _ctx = ctx;
        }

        public void CreateAppointment(Appointment appointment)
        {
            _ctx.Appointments.Add(appointment); 
            _ctx.SaveChanges(); 
        }

        public IEnumerable<Appointment> ReadAllAppointments()
        {
            return _ctx.Appointments;
        }

        public List<Appointment> ReadAppointmentsOfPatientByPatientId(int patientId)
        {
            return _ctx.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Physician)
            .Where(a => a.PatientId == patientId)
            .ToList();
        }

        public List<Appointment> ReadAppointmentsOfPhysicianByPhysicianId(int physicianId)
        {
            return _ctx.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Physician)
            .Where(a => a.PhysicianId == physicianId)
            .ToList();
        }
    }
}