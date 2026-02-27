using Chipsoft.Assignments.EPDConsole.BL;
using Chipsoft.Assignments.EPDConsole.BL.Domain;
using Chipsoft.Assignments.EPDConsole.DAL;
using Chipsoft.Assignments.EPDConsole.DAL.Repositories;
using Chipsoft.Assignments.EPDConsole.UI.Extensions;

namespace Chipsoft.Assignments.EPDConsole.UI
{
    public class Program
    {
        //Don't create EF migrations, use the reset db option
        //This deletes and recreates the db, this makes sure all tables exist
        private static IPatientManager patientManager = null!;
        private static IPatientRepository patientRepository = null!; 
        private static IPhysicianManager physicianManager = null!;
        private static IPhysicianRepository physicianRepository = null!; 
        private static IAppointmentManager appointmentManager = null!;
        private static IAppointmentRepository appointmentRepository = null!; 
        private static EPDDbContext dbContext = null!;

        private static void AddPatient()
        {

            Console.Clear();
            Console.WriteLine("=== Nieuwe patient toevoegen ===\n");
        
            // FirstName
            string firstName;
            while(true)
            {
                Console.Write("Voornaam: ");
                firstName = Console.ReadLine()!.Trim();
                if (!string.IsNullOrWhiteSpace(firstName))
                    break;
                Console.WriteLine("Voornaam mag niet leeg zijn.\n");
            }
        
            // LastName
            string lastName;
            while(true)
            {
                Console.Write("Achternaam: ");
                lastName = Console.ReadLine()!.Trim();
                if (!string.IsNullOrWhiteSpace(lastName))
                    break;
                Console.WriteLine("Achternaam mag niet leeg zijn.\n");
            }
        
            // Gender
            Gender gender;
            while (true)
            {
                Console.WriteLine("Geslacht kiezen:");
                Console.WriteLine("0 - Man");
                Console.WriteLine("1 - Vrouw");
                Console.WriteLine("2 - Andere");
                Console.Write("Uw keuze: ");
                string genderInput = Console.ReadLine()!.Trim();

                if (int.TryParse(genderInput, out int genderInt) && Enum.IsDefined(typeof(Gender), genderInt))
                {
                    gender = (Gender)genderInt;
                    break;
                }
                Console.WriteLine("Ongeldige invoer. Kies 0, 1 of 2.\n");
            }

            // DateOfBirth
            DateTime dateOfBirth;
            while (true)
            {
                Console.Write("Geboortedatum (dd-MM-yyyy): ");
                string? dobInput = Console.ReadLine();

                if (DateTime.TryParseExact(dobInput, "dd-MM-yyyy", null,
                    System.Globalization.DateTimeStyles.None, out dateOfBirth))
                {
                    if (dateOfBirth > DateTime.Today)
                    {
                        Console.WriteLine("Geboortedatum kan niet in de toekomst liggen.\n");
                        continue;
                    }
                    break;
                }
                Console.WriteLine("Ongeldige datum. Gebruik het formaat dd-MM-yyyy.\n");
            }

            // IBAN
            string iban;
            while (true)
            {
                Console.Write("IBAN: ");
                iban = Console.ReadLine()!.Trim();
                if (!string.IsNullOrWhiteSpace(iban))
                    break;
                Console.WriteLine("IBAN mag niet leeg zijn.\n");
            }

            // Address
            string address;
            while (true)
            {
                Console.Write("Adres: ");
                address = Console.ReadLine()!.Trim();
                if (!string.IsNullOrWhiteSpace(address))
                    break;
                Console.WriteLine("Adres mag niet leeg zijn.\n");
            }

            try
            {
                var patient = patientManager.AddPatient(
                    firstName,
                    lastName,
                    gender,
                    dateOfBirth,
                    iban,
                    address);

                Console.WriteLine($"\nPatient '{patient.FirstName} {patient.LastName}' succesvol toegevoegd!\n");
            }
            catch (DomainException ex)
            {
                Console.WriteLine($"\nFout bij toevoegen van patient: {ex.Message}\n");
            }

            Console.WriteLine("Druk op een toets om terug te keren naar het menu...");
            Console.ReadKey();
        }

        private static void ShowAppointment() // Time is up 
        {
            Console.Clear();
            Console.WriteLine("=== Afspraken tonen ===\n");
            Console.WriteLine("Welke afspraken wil je zien?: \n");

            Console.WriteLine("1 - Alle afspraken");
            Console.WriteLine("2 - Arts");
            Console.WriteLine("3 - Patient");


            int intChoiceInput;
            while (true)
            {
                Console.Write("\nUw keuze: ");
                string input = Console.ReadLine()!.Trim();

                if (int.TryParse(input, out intChoiceInput) && (intChoiceInput == 1 || intChoiceInput == 2 || intChoiceInput == 3))
                    break;

                Console.WriteLine("Ongeldige invoer. Kies 1, 2 of 3.\n");
            }

            if (intChoiceInput == 1)
            {
                IEnumerable<Appointment> appointments = appointmentManager.GetAllAppointments(); 

                if (!appointments.Any())
                {
                    Console.WriteLine("Er zijn geen afspraken om te tonen.");
                    Console.WriteLine("Druk op een toets om terug te keren naar het menu...");
                    Console.ReadKey();
                    return;
                }
                
                foreach (Appointment a in appointments)
                {
                    Console.WriteLine(a.GetInfo());
                }
                Console.WriteLine("Druk op een toets om terug te keren naar het menu...");
                Console.ReadKey();
            }

            if (intChoiceInput == 2)
            {
                Console.WriteLine("=== Arts tonen ===\n");
                IEnumerable<Physician> physicians = physicianManager.GetAll(); 

                if (!physicians.Any())
                {
                    Console.WriteLine("Er zijn geen artsen om te tonen.");
                    Console.WriteLine("Druk op een toets om terug te keren naar het menu...");
                    Console.ReadKey();
                    return;
                }

                foreach (Physician p in physicians)
                {
                    Console.WriteLine(p.GetInfo());
                }

                int physicianId;
                while (true)
                {
                    Console.Write("\nVoer het ID van de arts in waar je de afspraken van wil tonen: ");
                    string input = Console.ReadLine()!.Trim();

                    if (int.TryParse(input, out physicianId) && physicians.Any(p => p.Id == physicianId))
                        break;

                    Console.WriteLine("Ongeldig ID. Probeer opnieuw.");
                }

                List<Appointment> filteredAppointmentsByPhisician = appointmentManager.GetAppointmentsOfPhysicianByPhysicianId(physicianId); 

                foreach (Appointment a in filteredAppointmentsByPhisician)
                {
                    Console.WriteLine(a.GetFullInfo());
                }
                Console.WriteLine("Druk op een toets om terug te keren naar het menu...");
                Console.ReadKey();

            }


            if (intChoiceInput == 3)
            {
                Console.WriteLine("=== Patienten tonen ===\n");
                IEnumerable<Patient> patients = patientManager.GetAll(); 

                if (!patients.Any())
                {
                    Console.WriteLine("Er zijn geen patienten om te tonen.");
                    Console.WriteLine("Druk op een toets om terug te keren naar het menu...");
                    Console.ReadKey();
                    return;
                }

                foreach (Patient p in patients)
                {
                    Console.WriteLine(p.GetInfo());
                }

                int patientId;
                while (true)
                {
                    Console.Write("\nVoer het ID van het patient in waar je de afspraken van wil tonen: ");
                    string input = Console.ReadLine()!.Trim();

                    if (int.TryParse(input, out patientId) && patients.Any(p => p.Id == patientId))
                        break;

                    Console.WriteLine("Ongeldig ID. Probeer opnieuw.");
                }

                List<Appointment> filteredAppointmentsByPatients = appointmentManager.GetAppointmentsOfPatientByPatientId(patientId); 

                foreach (Appointment a in filteredAppointmentsByPatients)
                {
                    Console.WriteLine(a.GetFullInfo());
                }
                Console.WriteLine("Druk op een toets om terug te keren naar het menu...");
                Console.ReadKey();
            }

        }

        private static void AddAppointment()
        {
            Console.Clear();
            Console.WriteLine("=== Nieuwe afspraak toevoegen ===\n");
            IEnumerable<Patient> patients = patientManager.GetAll(); 
            if (!patients.Any())
            {
                Console.WriteLine("Er zijn geen patienten om afspraken mee te maken.");
                Console.WriteLine("Druk op een toets om terug te keren naar het menu...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Selecteer een patient voor wie je een afspraak wilt maken:\n");
            foreach (Patient p in patients)
            {
                Console.WriteLine(p.GetInfo());
            }
            // PatientId
            int patientId;
            while (true)
            {
                Console.Write("\nVoer het ID van de patiënt in: ");
                string input = Console.ReadLine()!.Trim();

                if (int.TryParse(input, out patientId) && patients.Any(p => p.Id == patientId))
                    break;

                Console.WriteLine("Ongeldig ID. Probeer opnieuw.");
            }

            Console.WriteLine("Met welke arts gaat deze patient of afspraak:\n");
            IEnumerable<Physician> physicians = physicianManager.GetAll(); 
            foreach (Physician p in physicians)
            {
                Console.WriteLine(p.GetInfo());
            }

            // PhysicianId
            int physicianId;
            while (true)
            {
                Console.Write("\nVoer het ID van de arts in: ");
                string input = Console.ReadLine()!.Trim();

                if (int.TryParse(input, out physicianId) && physicians.Any(p => p.Id == physicianId))
                    break;

                Console.WriteLine("Ongeldig ID. Probeer opnieuw.");
            }

            // Room
            string room;
            while(true)
            {
                Console.Write("In welke kamer zal dit plaatsvinden: ");
                room = Console.ReadLine()!.Trim();
                if (!string.IsNullOrWhiteSpace(room))
                    break;
                Console.WriteLine("Kamer mag niet leeg zijn.\n");
            }
        
            // Date of appointment
            DateTime date;
            while (true)
            {
                Console.Write("Afspraakdatum (31-12-2000 15:30): ");
                string? dobInput = Console.ReadLine();

                if (DateTime.TryParseExact(
                    dobInput,
                    "dd-MM-yyyy HH:mm",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out date))
                    {              
                    if (date < DateTime.Now)
                        {
                            Console.WriteLine("Afspraak kan niet in het verleden liggen.\n");
                            continue;
                        }
                        break;
                    }
                Console.WriteLine("Ongeldige datum. Gebruik het formaat dd-MM-yyyy.\n");
            }

            // Room
            int durationInHours;
            while(true)
            {
                Console.Write("Duur van het afspraak in uren: ");
                string input = Console.ReadLine()!.Trim();
                if(int.TryParse(input, out durationInHours))
                {
                    if (durationInHours < 0)
                    {
                        Console.WriteLine("De duur moet groter zijn dan 0.\n");
                        continue;
                    }
                    break;
                }
                Console.WriteLine("Ongeldige invoer. Geef een geldig getal in.\n");
            }

            try
            {
                var appointment = appointmentManager.AddAppointment(
                    physicianId,
                    patientId,
                    room,
                    date,
                    durationInHours);

                Console.WriteLine($"\nAfspraak succesvol toegevoegd!\n");
            }
            catch (DomainException ex)
            {
                Console.WriteLine($"\nFout bij toevoegen van een afspraak: {ex.Message}\n");
            }


            Console.WriteLine("Druk op een toets om terug te keren naar het menu...");
            Console.ReadKey();
        }

        private static void DeletePhysician()
        {
            Console.Clear();
            Console.WriteLine("=== Arts verwijderen ===\n");

            IEnumerable<Physician> physicians = physicianManager.GetAll(); 

            if (!physicians.Any())
            {
                Console.WriteLine("Er zijn geen artsen om te verwijderen.");
                Console.WriteLine("Druk op een toets om terug te keren naar het menu...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Selecteer de arts die u wilt verwijderen:\n");
            foreach (Physician p in physicians)
            {
                Console.WriteLine(p.GetInfo());
            }

           
            int physicianId;
            while (true)
            {
                Console.Write("\nVoer het ID van de arts in: ");
                string input = Console.ReadLine()!.Trim();

                if (int.TryParse(input, out physicianId) && physicians.Any(p => p.Id == physicianId))
                    break;

                Console.WriteLine("Ongeldig ID. Probeer opnieuw.");
            }

            
            Console.Write("Weet u zeker dat u deze arts wilt verwijderen? (j/n): ");
            string? confirm = Console.ReadLine()?.Trim().ToLower();
            if (confirm != "j")
            {
                Console.WriteLine("Verwijderen geannuleerd.");
                Console.WriteLine("Druk op een toets om terug te keren naar het menu...");
                Console.ReadKey();
                return;
            }

            
            try
            {
                physicianManager.Remove(physicianId);
                Console.WriteLine($"\nArts met ID {physicianId} is succesvol verwijderd.");
            }
            catch (DomainException ex)
            {
                Console.WriteLine($"\nFout bij verwijderen: {ex.Message}");
            }

            Console.WriteLine("Druk op een toets om terug te keren naar het menu...");
            Console.ReadKey(); 
        }

        private static void AddPhysician()
        {
            Console.Clear();
            Console.WriteLine("=== Nieuwe arts toevoegen ===\n");
        
            // FirstName
            string firstName;
            while(true)
            {
                Console.Write("Voornaam: ");
                firstName = Console.ReadLine()!.Trim();
                if (!string.IsNullOrWhiteSpace(firstName))
                    break;
                Console.WriteLine("Voornaam mag niet leeg zijn.\n");
            }
        
            // LastName
            string lastName;
            while(true)
            {
                Console.Write("Achternaam: ");
                lastName = Console.ReadLine()!.Trim();
                if (!string.IsNullOrWhiteSpace(lastName))
                    break;
                Console.WriteLine("Achternaam mag niet leeg zijn.\n");
            }
        
            // Gender
            Gender gender;
            while (true)
            {
                Console.WriteLine("Geslacht kiezen:");
                Console.WriteLine("0 - Man");
                Console.WriteLine("1 - Vrouw");
                Console.WriteLine("2 - Andere");
                Console.Write("Uw keuze: ");
                string genderInput = Console.ReadLine()!.Trim();

                if (int.TryParse(genderInput, out int genderInt) && Enum.IsDefined(typeof(Gender), genderInt))
                {
                    gender = (Gender)genderInt;
                    break;
                }
                Console.WriteLine("Ongeldige invoer. Kies 0, 1 of 2.\n");
            }

            // DateOfBirth
            DateTime dateOfBirth;
            while (true)
            {
                Console.Write("Geboortedatum (dd-MM-yyyy): ");
                string? dobInput = Console.ReadLine();

                if (DateTime.TryParseExact(dobInput, "dd-MM-yyyy", null,
                    System.Globalization.DateTimeStyles.None, out dateOfBirth))
                {
                    if (dateOfBirth > DateTime.Today)
                    {
                        Console.WriteLine("Geboortedatum kan niet in de toekomst liggen.\n");
                        continue;
                    }
                    break;
                }
                Console.WriteLine("Ongeldige datum. Gebruik het formaat dd-MM-yyyy.\n");
            }

            // Specialty
            string specialty;
            while (true)
            {
                Console.Write("Specialiteit: ");
                specialty = Console.ReadLine()!.Trim();
                if (!string.IsNullOrWhiteSpace(specialty))
                    break;
                Console.WriteLine("Specialiteit mag niet leeg zijn.\n");
            }

            try
            {
                var physician = physicianManager.AddPhysician(
                    firstName,
                    lastName,
                    gender,
                    dateOfBirth,
                    specialty);

                Console.WriteLine($"\nArts '{physician.FirstName} {physician.LastName}' succesvol toegevoegd!\n");
            }
            catch (DomainException ex)
            {
                Console.WriteLine($"\nFout bij toevoegen van patient: {ex.Message}\n");
            }

            Console.WriteLine("Druk op een toets om terug te keren naar het menu...");
            Console.ReadKey();
        }

        private static void DeletePatient()
        {
            Console.Clear();
            Console.WriteLine("=== Patient verwijderen ===\n");

            IEnumerable<Patient> patients = patientManager.GetAll(); 

            if (!patients.Any())
            {
                Console.WriteLine("Er zijn geen patiënten om te verwijderen.");
                Console.WriteLine("Druk op een toets om terug te keren naar het menu...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Selecteer de patiënt die u wilt verwijderen:\n");
            foreach (Patient p in patients)
            {
                Console.WriteLine(p.GetInfo());
            }

           
            int patientId;
            while (true)
            {
                Console.Write("\nVoer het ID van de patiënt in: ");
                string input = Console.ReadLine()!.Trim();

                if (int.TryParse(input, out patientId) && patients.Any(p => p.Id == patientId))
                    break;

                Console.WriteLine("Ongeldig ID. Probeer opnieuw.");
            }

            
            Console.Write("Weet u zeker dat u deze patiënt wilt verwijderen? (j/n): ");
            string? confirm = Console.ReadLine()?.Trim().ToLower();
            if (confirm != "j")
            {
                Console.WriteLine("Verwijderen geannuleerd.");
                Console.WriteLine("Druk op een toets om terug te keren naar het menu...");
                Console.ReadKey();
                return;
            }

            
            try
            {
                patientManager.Remove(patientId);
                Console.WriteLine($"\nPatient met ID {patientId} is succesvol verwijderd.");
            }
            catch (DomainException ex)
            {
                Console.WriteLine($"\nFout bij verwijderen: {ex.Message}");
            }

            Console.WriteLine("Druk op een toets om terug te keren naar het menu...");
            Console.ReadKey();
        }


        #region FreeCodeForAssignment
        static void Main(string[] args)
        {  
            dbContext = new EPDDbContext(); 
            patientRepository = new PatientRepository(dbContext); 
            physicianRepository = new PhysicianRepository(dbContext); 
            appointmentRepository = new AppointmentRepository(dbContext);  

            patientManager = new PatientManager(patientRepository);
            physicianManager = new PhysicianManager(physicianRepository);
            appointmentManager = new AppointmentManager(appointmentRepository, patientRepository, physicianRepository); 

            while (ShowMenu())
            {
                //Continue
            }
        }

        public static bool ShowMenu()
        {
            Console.Clear();
            foreach (var line in File.ReadAllLines("UI/logo.txt"))
            {
                Console.WriteLine(line);
            }
            Console.WriteLine("");
            Console.WriteLine("1 - Patient toevoegen");
            Console.WriteLine("2 - Patienten verwijderen");
            Console.WriteLine("3 - Arts toevoegen");
            Console.WriteLine("4 - Arts verwijderen");
            Console.WriteLine("5 - Afspraak toevoegen");
            Console.WriteLine("6 - Afspraken inzien");
            Console.WriteLine("7 - Sluiten");
            Console.WriteLine("8 - Reset db");

            if (int.TryParse(Console.ReadLine(), out int option))
            {
                switch (option)
                {
                    case 1:
                        AddPatient();
                        return true;
                    case 2:
                        DeletePatient();
                        return true;
                    case 3:
                        AddPhysician();
                        return true;
                    case 4:
                        DeletePhysician();
                        return true;
                    case 5:
                        AddAppointment();
                        return true;
                    case 6:
                        ShowAppointment();
                        return true;
                    case 7:
                        return false;
                    case 8:
                        EPDDbContext dbContext = new EPDDbContext();
                        dbContext.Database.EnsureDeleted();
                        dbContext.Database.EnsureCreated();
                        return true;
                    default:
                        return true;
                }
            }
            return true;
        }

        #endregion
    }
}