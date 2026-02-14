

public class Physician : Person
{
    public string Specialty { get; set; }
    public ICollection<Appointment> Appointments { get; } = new List<Appointment>();
}