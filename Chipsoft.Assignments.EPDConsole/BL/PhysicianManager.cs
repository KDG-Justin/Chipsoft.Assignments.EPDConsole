using Chipsoft.Assignments.EPDConsole.BL.Domain;

namespace Chipsoft.Assignments.EPDConsole.BL
{
    public class PhysicianManager : BaseManager<Physician> ,IPhysicianManager
    {

        public PhysicianManager(IPhysicianRepository repo) : base(repo)
        {
        }

        private static void ValidatePhysician(string firstName, string lastName, DateTime dateOfBirth, string specialty)
       {
        if (string.IsNullOrWhiteSpace(firstName)) throw new DomainException("Voornaam is verplicht");
        if (string.IsNullOrWhiteSpace(lastName)) throw new DomainException("Achternaam is verplicht");
        if (dateOfBirth > DateTime.Today) throw new DomainException("Geboortedatum mag niet in de toekomst liggen");
        if (string.IsNullOrWhiteSpace(specialty)) throw new ArgumentException("Specialty is verplicht", nameof(specialty));
        }

         public Physician AddPhysician(string firstName, string lastName, Gender gender, DateTime dateOfBirth, string specialty)
        {
            ValidatePhysician(firstName, lastName, dateOfBirth, specialty); 
            Physician newPhysician = new Physician(firstName, lastName, gender, dateOfBirth, specialty);

            _repo.Create(newPhysician);
            return newPhysician; 

            
        }
    }
}