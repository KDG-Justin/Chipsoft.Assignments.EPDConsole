using Chipsoft.Assignments.EPDConsole.BL.Domain;


namespace Chipsoft.Assignments.EPDConsole.UI.Extensions
{
    public static class AppointmentExtension
    {
        public static string GetInfo(this Appointment appointment)
        {
            return string.Format(
            "AFSPRAAK\n" +
            "ID             : {0}\n" +
            "Room           : {1}\n" +
            "Datum & tijd   : {2:dd-MM-yyyy HH:mm}\n" +
            "Duur (uren)    : {3}\n" +
            "\n",
            appointment.Id,
            appointment.Room,
            appointment.Date,
            appointment.DurationInMinutes
        );
            
        }

        public static string GetFullInfo(this Appointment appointment)
        {
            return string.Format(
            "AFSPRAAK\n" +
            "Arts           : {0} {1}\n" +
            "Patient        : {2} {3}\n" +
            "Room           : {4}\n" +
            "Datum & tijd   : {5:dd-MM-yyyy HH:mm}\n" +
            "\n",
            appointment.Physician.FirstName,
            appointment.Physician.LastName,
            appointment.Patient.FirstName,
            appointment.Patient.LastName,
            appointment.Room,
            appointment.Date
        );
            
        }
        
    }
}