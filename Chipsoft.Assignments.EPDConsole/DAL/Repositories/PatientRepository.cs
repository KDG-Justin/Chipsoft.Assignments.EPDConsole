using Chipsoft.Assignments.EPDConsole.BL.Domain;

namespace Chipsoft.Assignments.EPDConsole.DAL.Repositories
{
    public class PatientRepository : BaseRepository<Patient>, IPatientRepository
    {


        public PatientRepository(EPDDbContext ctx) : base(ctx)
        {
        }
    }
}