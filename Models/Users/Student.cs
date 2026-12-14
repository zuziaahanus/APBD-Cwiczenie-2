public class Student : User
{
    public override int RentalLimit => 2;
    public override string UserType => "Student";

    public Student(string firstName, string lastName)
        : base(firstName, lastName)
    {
    }
}