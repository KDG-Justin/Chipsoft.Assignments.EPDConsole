using Chipsoft.Assignments.EPDConsole.BL.Domain;

namespace Chipsoft.Assignments.EPDConsole.BL
{
    public class PhysicianManager : IPhysicianManager
    {
        private readonly IUnitOfWork _uow;

        public PhysicianManager(IUnitOfWork uow)
        {
            _uow = uow; 
        }

         public Physician AddPhysician(string firstName, string lastName, Gender gender, DateTime dateOfBirth, string specialty)
        {
            try
            {
                Physician newPhysician = new Physician(firstName, lastName, gender, dateOfBirth, specialty);

                _uow.physicianRepo.CreatePhysician(newPhysician);
                _uow.Save(); 
                return newPhysician; 

            }catch (ArgumentException ex)
            {
                throw new DomainException(ex.Message);
            }
        }


        public void RemovePhysician(int physicianId)
        {
            _uow.physicianRepo.DeletePhysician(physicianId);
            _uow.Save();
        }

        public IEnumerable<Physician> GetAllPhysicians()
        {
            return _uow.physicianRepo.ReadAllPhysicians(); 
        }

        public Physician GetPhysician(int physicianId)
        {
            try
            {
                return _uow.physicianRepo.ReadPhysician(physicianId); 

            }catch (InvalidOperationException ex)
            {
                throw new DomainException(ex.Message);
            }
        }
    }
}