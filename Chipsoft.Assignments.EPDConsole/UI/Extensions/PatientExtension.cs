using Chipsoft.Assignments.EPDConsole.BL.Domain;

namespace Chipsoft.Assignments.EPDConsole.UI.Extensions
{
    public static class PatientExtension
    {
        public static string GetInfo(this Patient patient)
        {
            return string.Format(
            "ID         : {5}\n" +    
            "Naam       : {0} {1}\n" +
            "Geslacht   : {2}\n" +
            "Geboorte   : {3:dd-MM-yyyy}\n" +
            "IBAN       : {4}\n" + 
            "\n",
            patient.FirstName,
            patient.LastName,
            patient.Gender.ToString(),        
            patient.DateOfBirth,
            patient.Iban,
            patient.Id.ToString()
        );
            
        }
        
    }
}