

public class Patient : Person
{
     public string Iban { get; set; } = null!;
     public string Address { get; set; } = null!;
     public ICollection<Appointment> Appointments { get; } = new List<Appointment>();
}