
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
            if (string.IsNullOrWhiteSpace(iban))
                throw new ArgumentException("Iban is verplicht", nameof(iban));
    
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Adres is verplicht", nameof(address));
    
            Iban = iban;
            Address = address;
        }
    
        
    }
}