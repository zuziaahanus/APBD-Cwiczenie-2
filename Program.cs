
EquipmentService equipmentService = new EquipmentService();
UserService userService = new UserService();
RentalService rentalService = new RentalService();
ReportService reportService = new ReportService();

// Dodawanie sprzętu
Laptop laptop = new Laptop("Dell Latitude", 16, "Intel i5");
Projector projector = new Projector("Epson", 3000, "Full HD");
Camera camera = new Camera("Canon EOS", 24, "CMOS");

equipmentService.AddEquipment(laptop);
equipmentService.AddEquipment(projector);
equipmentService.AddEquipment(camera);

// Dodawanie użytkowników
Student student = new Student("Anna", "Kowalska");
Employee employee = new Employee("Jan", "Nowak");

userService.AddUser(student);
userService.AddUser(employee);

// Wyświetlanie sprzętu
Console.WriteLine("===== DOSTĘPNY SPRZĘT =====");

foreach (Equipment equipment in equipmentService.GetAvailableEquipment())
{
    Console.WriteLine(equipment);
}

// TEST OZNACZANIA SPRZĘTU JAKO NIEDOSTĘPNEGO
Console.WriteLine("===== TEST NIEDOSTĘPNEGO SPRZĘTU =====");

equipmentService.MarkUnavailable(camera.Id);

Console.WriteLine(camera);

// Przywrócenie dostępności po teście
camera.MarkAvailable();

// TEST LIMITU STUDENTA
Console.WriteLine("\n===== TEST LIMITU STUDENTA =====");

Rental test1 = rentalService.Rent(student, laptop, 5);
Rental test2 = rentalService.Rent(student, projector, 5);

// TEST LIMITU PRACOWNIKA
Console.WriteLine("\n===== TEST LIMITU PRACOWNIKA =====");

Laptop l1 = new Laptop("Test Laptop 1", 8, "Intel i3");
Laptop l2 = new Laptop("Test Laptop 2", 16, "Intel i5");
Projector p1 = new Projector("Test Projector 1", 2500, "HD");
Camera c1 = new Camera("Test Camera 1", 20, "CMOS");
Camera c2 = new Camera("Test Camera 2", 24, "CMOS");
Camera c3 = new Camera("Test Camera 3", 24, "CMOS");

equipmentService.AddEquipment(l1);
equipmentService.AddEquipment(l2);
equipmentService.AddEquipment(p1);
equipmentService.AddEquipment(c1);
equipmentService.AddEquipment(c2);
equipmentService.AddEquipment(c3);

Rental e1 = rentalService.Rent(employee, l1, 5);
Rental e2 = rentalService.Rent(employee, l2, 5);
Rental e3 = rentalService.Rent(employee, p1, 5);
Rental e4 = rentalService.Rent(employee, c1, 5);
Rental e5 = rentalService.Rent(employee, c2, 5);

try
{
    rentalService.Rent(employee, c3, 5);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Oczekiwany błąd: {ex.Message}");
}

// Zwracamy sprzęt testowy
rentalService.ReturnEquipment(e1.Id);
rentalService.ReturnEquipment(e2.Id);
rentalService.ReturnEquipment(e3.Id);
rentalService.ReturnEquipment(e4.Id);
rentalService.ReturnEquipment(e5.Id);
try
{
    rentalService.Rent(student, camera, 5);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Oczekiwany błąd: {ex.Message}");
}

rentalService.ReturnEquipment(test1.Id);
rentalService.ReturnEquipment(test2.Id);

// Udane wypożyczenie
Console.WriteLine("\n===== WYPOŻYCZENIE =====");

Rental rental1 = rentalService.Rent(student, laptop, 7);
Console.WriteLine($"Wypożyczono: {rental1.Equipment.Name}");

// Błędna operacja
Console.WriteLine("\n===== TEST BŁĘDNEJ OPERACJI =====");

try
{
    rentalService.Rent(employee, laptop, 5);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Błąd: {ex.Message}");
}

// Zwrot w terminie
Console.WriteLine("\n===== ZWROT W TERMINIE =====");

rentalService.ReturnEquipment(rental1.Id);
Console.WriteLine("Sprzęt został zwrócony.");

// Aktywne przeterminowane wypożyczenie
Console.WriteLine("\n===== PRZETERMINOWANE WYPOŻYCZENIE =====");

Rental rental2 = rentalService.Rent(
    employee,
    projector,
    1,
    DateTime.Now.AddDays(-3)
);

Console.WriteLine($"Wypożyczono: {rental2.Equipment.Name}");
Console.WriteLine($"Termin zwrotu: {rental2.DueDate}");

// Zwrot po terminie z naliczeniem kary
Console.WriteLine("\n===== TEST NALICZANIA KARY =====");

Rental rental3 = rentalService.Rent(
    employee,
    camera,
    1,
    DateTime.Now.AddDays(-3)
);

rental3.Return(DateTime.Now, 10m);

Console.WriteLine($"Zwrócono: {rental3.Equipment.Name}");
Console.WriteLine($"Naliczona kara: {rental3.Penalty} zł");

// Aktywne wypożyczenia studenta
Console.WriteLine("\n===== AKTYWNE WYPOŻYCZENIA STUDENTA =====");

foreach (Rental rental in rentalService.GetActiveRentalsForUser(student.Id))
{
    Console.WriteLine($"{rental.Equipment.Name} | Termin zwrotu: {rental.DueDate}");
}

// Przeterminowane wypożyczenia
Console.WriteLine("\n===== PRZETERMINOWANE WYPOŻYCZENIA =====");

foreach (Rental rental in rentalService.GetOverdueRentals())
{
    Console.WriteLine($"{rental.Equipment.Name} | Termin zwrotu: {rental.DueDate}");
}

// Raport
Console.WriteLine("\n===== RAPORT =====");

reportService.ShowReport(rentalService.GetAllRentals());

Console.WriteLine("\nNaciśnij dowolny klawisz, aby zakończyć.");
Console.ReadKey();
