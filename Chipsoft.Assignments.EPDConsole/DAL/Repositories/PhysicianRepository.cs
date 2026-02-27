using Chipsoft.Assignments.EPDConsole.BL.Domain;

namespace Chipsoft.Assignments.EPDConsole.DAL.Repositories
{
    

    public class PhysicianRepository : BaseRepository<Physician>, IPhysicianRepository
    {


        public PhysicianRepository(EPDDbContext ctx) : base(ctx)
        {
        }
    }
}