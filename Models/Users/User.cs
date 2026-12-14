public abstract class User
{
    public Guid Id { get; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public abstract int RentalLimit { get; }
    public abstract string UserType { get; }

    protected User(string firstName, string lastName)
    {
        Id = Guid.NewGuid();
        FirstName = firstName;
        LastName = lastName;
    }

    public override string ToString()
    {
        return $"{UserType}: {FirstName} {LastName} | ID: {Id}";
    }
}