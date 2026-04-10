// SalesStaff class inheriting from EmployeeBonus
class SalesStaff : EmployeeBonus
{
    private double totalSales;
    private double commissionRate;

    // Constructor to initialize sales staff details
    public SalesStaff(string name, double sales, double rate)
        : base(name)
    {
        this.totalSales = sales;
        this.commissionRate = rate;
    }

    // Override method to calculate bonus based on total sales and commission rate
    public override double CalculateBonus()
    {
        return totalSales * commissionRate;
    }

    // Override method to return performance rating based on total sales
    public override double GetPerformanceRating()
    {
        if (totalSales >= 200000) return 5.0;
        if (totalSales >= 100000) return 4.0;
        return 3.0;
    }

    // Method to calculate and display bonus with a specified level (e.g., "Annual")
    public void CalculateBonus(string level)
    {
        Console.WriteLine($"{employeeName} [{level} Bonus]: {CalculateBonus():C}");
    }
}
