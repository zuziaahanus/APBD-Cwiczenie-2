public class Rental
{
    public Guid Id { get; }
    public User User { get; }
    public Equipment Equipment { get; }
    public DateTime RentalDate { get; }
    public DateTime DueDate { get; }
    public DateTime? ReturnDate { get; private set; }
    public decimal Penalty { get; private set; }

    public bool IsActive => ReturnDate == null;

    public bool IsLate =>
        ReturnDate.HasValue && ReturnDate.Value > DueDate;

    public Rental(User user, Equipment equipment, DateTime rentalDate, int rentalDays)
    {
        Id = Guid.NewGuid();
        User = user;
        Equipment = equipment;
        RentalDate = rentalDate;
        DueDate = rentalDate.AddDays(rentalDays);
        Penalty = 0;
    }

    public void Return(DateTime returnDate, decimal penaltyPerDay)
    {
        if (!IsActive)
            throw new InvalidOperationException("Sprzęt został już zwrócony.");

        ReturnDate = returnDate;

        if (returnDate > DueDate)
        {
            int lateDays = (returnDate.Date - DueDate.Date).Days;
            Penalty = lateDays * penaltyPerDay;
        }

        Equipment.MarkAvailable();
    }
}