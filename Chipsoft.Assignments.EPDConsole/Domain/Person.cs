

public abstract class Person
{
    public int Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string FastName { get; set; } = null!;
    public Gender Gender { get; set; }
    public DateTime DateOfBirth { get; set; }
}