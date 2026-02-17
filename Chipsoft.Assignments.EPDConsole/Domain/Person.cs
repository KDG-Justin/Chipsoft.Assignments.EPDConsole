

public abstract class Person
{
    public int Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public Gender Gender { get; set; }
    public DateTime DateOfBirth { get; set; }


    protected Person() { } // EF Core

    protected Person(
        string firstName,
        string lastName,
        Gender gender,
        DateTime dateOfBirth)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("Voornaam is verplicht", nameof(firstName));

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Achternaam is verplicht", nameof(lastName));

        if (dateOfBirth > DateTime.Today)
            throw new ArgumentException("Geboortedatum mag niet in de toekomst liggen", nameof(dateOfBirth));

        FirstName = firstName;
        LastName = lastName;
        Gender = gender;
        DateOfBirth = dateOfBirth;
    }
}