using Chipsoft.Assignments.EPDConsole.BL.Domain;

namespace Chipsoft.Assignments.EPDConsole.DAL.Repositories
{
    

    public class PhysicianRepository : IPhysicianRepository
    {
        private readonly EPDDbContext _ctx;


        public PhysicianRepository(EPDDbContext ctx)
        {
            _ctx = ctx;
        }


        public void CreatePhysician(Physician physician)
        {
            _ctx.Physicians.Add(physician); 
        }

        public void DeletePhysician(int physicianId)
        {
            var physician = _ctx.Physicians.Find(physicianId);

            if (physician == null) return;

            _ctx.Physicians.Remove(physician); 
        }

        public IEnumerable<Physician> ReadAllPhysicians()
        {
            return _ctx.Physicians; 
        }

        public Physician ReadPhysician(int physicianId)
        {
            return _ctx.Physicians.Find(physicianId) ??
            throw new InvalidOperationException($"Patient met id {physicianId} niet gevonden");
        }
    }
}