// Main program to test Vehicle Rental System and Employee Bonus System

// Question 1: Vehicle Rental System
Console.WriteLine("===== Question 1: Vehicle Rental System =====\n");

// Create instances of Car and Motorcycle
Car car = new Car("ABC123", "Toyota Corolla", 50, 20);
Motorcycle moto = new Motorcycle("XYZ789", "Honda CB500", 15, 5, 0.10);

double carCost = car.CalculateRentalCost(7);
double motoCost = moto.CalculateRentalCost(8);

// Display rental costs
Console.WriteLine($"Car rental cost for 7 days: {carCost:C}");
Console.WriteLine($"Motorcycle rental cost for 8 hours: {motoCost:C}");
Console.WriteLine();

Console.WriteLine("-- Car DisplayInfo --");
car.DisplayInfo("Short");
car.DisplayInfo("Full");

Console.WriteLine("\n-- Motorcycle DisplayInfo --");
moto.DisplayInfo("Short");
moto.DisplayInfo("Full");

// Question 2: Employee Bonus System
Console.WriteLine("\n===== Question 2: Employee Bonus System =====\n");

// Create instances of Manager and SalesStaff
EmployeeBonus[] employees = new EmployeeBonus[3];
employees[0] = new Manager("Alice", 60000, 5000);
employees[1] = new Manager("Bob", 75000, 7000);
employees[2] = new SalesStaff("Carol", 200000, 0.05);

// Display bonus information and calculate bonuses
foreach (EmployeeBonus emp in employees)
{
    emp.DisplayBonusInfo();
    if (emp is Manager mgr)
        mgr.CalculateBonus("Annual");
    else if (emp is SalesStaff ss)
        ss.CalculateBonus("Annual");
    Console.WriteLine();
}

