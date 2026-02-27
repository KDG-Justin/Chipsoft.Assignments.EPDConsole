

namespace Chipsoft.Assignments.EPDConsole.BL.Domain
{
    public class Physician : Person
    {
        public string Specialty { get; private set; } = null!;
        public ICollection<Appointment> Appointments { get; } = new List<Appointment>();

        protected Physician() { } // EF

        public Physician(string firstName, string lastName, Gender gender, DateTime dateOfBirth, string specialty)
        : base(firstName, lastName, gender, dateOfBirth)
        {
            Specialty = specialty;
        }
    }
}