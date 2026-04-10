// Base class for Employee Bonus System
class EmployeeBonus
{
    // Protected member to store employee name, accessible by derived classes
    protected string employeeName;

    // Constructor to initialize employee name
    public EmployeeBonus(string name)
    {
        this.employeeName = name;
    }

    // Virtual method to calculate bonus, to be overridden by derived classes
    public virtual double CalculateBonus()
    {
        return 0.0;
    }

    // Virtual method to get performance rating, to be overridden by derived classes
    public virtual double GetPerformanceRating()
    {
        return 0.0;
    }

    // Method to display bonus information
    public void DisplayBonusInfo()
    {
        Console.WriteLine($"Employee: {employeeName}, Bonus: {CalculateBonus():C}, Performance Rating: {GetPerformanceRating():F1}");
    }
}
