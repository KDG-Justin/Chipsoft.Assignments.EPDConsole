namespace Chipsoft.Assignments.EPDConsole.BL.Domain
{
    public class Appointment 
    {
        public int Id { get; private set; }

        public int PhysicianId { get; private set; }
        public Physician Physician { get; private set; } = null!;

        public int PatientId { get; private set; }
        public Patient Patient { get; private set; } = null!;

        public string Room { get; private set; } = null!;
        public DateTime Date { get; private set; }
        public int DurationInHours { get; private set;}

        protected Appointment() { } // EF

        public Appointment(
            Physician physician,
            Patient patient,
            string room,
            DateTime date,
            int durationInHours)
        {
            Physician = physician ?? throw new ArgumentNullException(nameof(physician));
            Patient = patient ?? throw new ArgumentNullException(nameof(patient));

            if (durationInHours <= 0)
                throw new ArgumentException("Duur moet groter zijn dan 0", nameof(durationInHours));

            PhysicianId = physician.Id;
            PatientId = patient.Id;

            Room = room;
            Date = date;
            DurationInHours = durationInHours;
        }
    }
}