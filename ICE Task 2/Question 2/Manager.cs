
// Manager class inheriting from EmployeeBonus
class Manager : EmployeeBonus
{
    private double baseSalary;
    private double leadershipBonus;

    // Constructor to initialize manager details
    public Manager(string name, double salary, double bonus)
        : base(name)
    {
        this.baseSalary = salary;
        this.leadershipBonus = bonus;
    }

    // Override method to calculate bonus based on base salary and leadership bonus
    public override double CalculateBonus()
    {
        return baseSalary * 0.10 + leadershipBonus;
    }

    // Override method to return a fixed performance rating for managers
    public override double GetPerformanceRating()
    {
        return 4.0;
    }

    // Method to calculate and display bonus with a specified level (e.g., "Annual")
    public void CalculateBonus(string level)
    {
        Console.WriteLine($"{employeeName} [{level} Bonus]: {CalculateBonus():C}");
    }
}
