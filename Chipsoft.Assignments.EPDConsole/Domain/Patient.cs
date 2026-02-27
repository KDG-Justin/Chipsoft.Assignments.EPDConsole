
namespace Chipsoft.Assignments.EPDConsole.BL.Domain
{
    

    public class Patient : Person
    {
        public string Iban { get; private set; } = null!;
        public string Address { get; private set; } = null!;
        public ICollection<Appointment> Appointments { get; } = new List<Appointment>();
    
        protected Patient() { } // EF
    
        public Patient(string firstName, string lastName, Gender gender, DateTime dateOfBirth, string iban, string address)
            : base(firstName, lastName, gender, dateOfBirth)
        {
            Iban = iban;
            Address = address;
        }
    
        
    }
}