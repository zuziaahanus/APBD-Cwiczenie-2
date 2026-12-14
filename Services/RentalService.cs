public class RentalService
{
    private readonly List<Rental> rentalList = new List<Rental>();
    private readonly decimal penaltyPerDay = 10m;

    public Rental Rent(User user, Equipment equipment, int rentalDays, DateTime? rentalDate = null)
{
    if (!equipment.IsAvailable)
        throw new InvalidOperationException("Sprzęt jest niedostępny.");

    int activeRentals = rentalList.Count(r =>
        r.User.Id == user.Id && r.IsActive);

    if (activeRentals >= user.RentalLimit)
        throw new InvalidOperationException("Użytkownik osiągnął limit wypożyczeń.");

    Rental rental = new Rental(
        user,
        equipment,
        rentalDate ?? DateTime.Now,
        rentalDays
    );

    rentalList.Add(rental);
    equipment.MarkUnavailable();

    return rental;
}

    public void ReturnEquipment(Guid rentalId)
    {
        Rental? rental = rentalList.FirstOrDefault(r =>
            r.Id == rentalId && r.IsActive);

        if (rental == null)
            throw new InvalidOperationException("Nie znaleziono aktywnego wypożyczenia.");

        rental.Return(DateTime.Now, penaltyPerDay);
    }

    public List<Rental> GetActiveRentalsForUser(Guid userId)
    {
        return rentalList
            .Where(r => r.User.Id == userId && r.IsActive)
            .ToList();
    }

    public List<Rental> GetOverdueRentals()
    {
        return rentalList
            .Where(r => r.IsActive && DateTime.Now > r.DueDate)
            .ToList();
    }

    public List<Rental> GetAllRentals()
    {
        return rentalList;
    }

        public List<Rental> GetCompletedRentals()
    {
        return rentalList.Where(r => !r.IsActive).ToList();
    }

        public List<Rental> GetAllActiveRentals()
    {
        return rentalList.Where(r => r.IsActive).ToList();
    }

        public List<Rental> GetRentalHistoryForUser(Guid userId)
    {
        return rentalList
            .Where(r => r.User.Id == userId)
            .ToList();
    }

}