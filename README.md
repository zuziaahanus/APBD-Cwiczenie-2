# University Equipment Rental System

## Project description
A console application written in C# for managing university equipment rentals.

## Main features
- Adding equipment and users.
- Supporting laptops, projectors and cameras.
- Supporting students and employees.
- Managing equipment availability.
- Renting and returning equipment.
- Enforcing rental limits.
- Calculating penalties for late returns.
- Listing active, overdue and completed rentals.
- Generating rental reports.

## Project structure
- Models – domain classes representing equipment, users and rentals.
- Services – business logic for managing equipment, users, rentals and reports.
- Program.cs – application entry point and demonstration scenario.

## Object-oriented design
The project uses inheritance and encapsulation.
Equipment is a base class for Laptop, Projector and Camera.
User is a base class for Student and Employee.
Business logic is separated into service classes.

## Cohesion and coupling
Each service has a specific responsibility.
EquipmentService manages equipment, UserService manages users,
RentalService handles rentals, and ReportService generates reports.
This separation improves cohesion and reduces coupling between components.

## Technologies
- C#
- .NET
- Git and GitHub

## How to run
1. Install the .NET SDK.
2. Clone the repository.
3. Open the project directory in a terminal.
4. Run the application using:

```bash
dotnet run
```
`
`
`
