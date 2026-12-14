public class ReportService
{
    public void ShowReport(List<Rental> rentals)
    {
        Console.WriteLine("\n===== RAPORT WYPOŻYCZEŃ =====");

        Console.WriteLine($"Liczba wszystkich wypożyczeń: {rentals.Count}");

        Console.WriteLine($"Aktywne wypożyczenia: {rentals.Count(r => r.IsActive)}");

        Console.WriteLine($"Zakończone wypożyczenia: {rentals.Count(r => !r.IsActive)}");

        Console.WriteLine($"Przeterminowane wypożyczenia: {rentals.Count(r => r.IsActive && DateTime.Now > r.DueDate)}");

        decimal totalPenalties = rentals.Sum(r => r.Penalty);

        Console.WriteLine($"Suma naliczonych kar: {totalPenalties} zł");

        Console.WriteLine("=============================");
    }
}