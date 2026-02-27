using Chipsoft.Assignments.EPDConsole.DAL.Repositories;


namespace Chipsoft.Assignments.EPDConsole.DAL.UoW
{
    public class UnitOfWork : IUnitOfWork
    {
        // Use only if you want to insert multiple commits example: AddPatients(List<Patient> patients)
        private readonly EPDDbContext _ctx;


        public IPatientRepository patientRepo { get; }
        public IPhysicianRepository physicianRepo { get; }
        public IAppointmentRepository appointmentRepo { get; }


        public UnitOfWork(EPDDbContext ctx)
        {
            _ctx = ctx;
            patientRepo = new PatientRepository(_ctx);
            physicianRepo = new PhysicianRepository(_ctx); 
            appointmentRepo = new AppointmentRepository(_ctx); 
        }


        public int Save()
        {
            return _ctx.SaveChanges(); 
        }


        public void Dispose()
        {
            _ctx.Dispose();
        }
    }
}