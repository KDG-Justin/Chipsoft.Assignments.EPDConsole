

public class Appointment 
{
    public int Id { get; set; }
    
    public int PhysicianId { get; set; }
    public Physician Physician { get; set; } = null!;

    public int PatientId { get; set; }
    public Patient Patient { get; set; } = null!;

    public string room { get; set; }
    public DateTime date { get; set; }
    public int DurationInHours { get; set;}
}