public class Employee : User
{
    public override int RentalLimit => 5;
    public override string UserType => "Employee";

    public Employee(string firstName, string lastName)
        : base(firstName, lastName)
    {
    }
}