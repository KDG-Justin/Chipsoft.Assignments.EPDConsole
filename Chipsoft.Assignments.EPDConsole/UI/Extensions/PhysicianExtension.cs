using Chipsoft.Assignments.EPDConsole.BL.Domain;

namespace Chipsoft.Assignments.EPDConsole.UI.Extensions
{
    public static class PhysicianExtension
    {
        public static string GetInfo(this Physician physician)
        {
            return string.Format(
            "ID             : {4}\n" +    
            "Naam           : {0} {1}\n" +
            "Specialiteit   : {2}\n" +
            "Geboorte       : {3:dd-MM-yyyy}\n" +
            "\n",
            physician.FirstName,
            physician.LastName,
            physician.Specialty,        
            physician.DateOfBirth,
            physician.Id.ToString()
        );
            
        }
        
    }
}