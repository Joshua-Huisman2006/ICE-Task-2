// Base Vehicle class
class Vehicle
{
    // Common properties for all vehicles
    private string registrationNumber;
    private string model;
    private double baseRate;

    // Constructor to initialize Vehicle properties
    public Vehicle(string reg, string model, double rate)
    {
        this.registrationNumber = reg;
        this.model = model;
        this.baseRate = rate;
    }

    // Getters and Setters
    public string RegistrationNumber { get => registrationNumber; }
    public string Model { get => model; set => model = value; }
    public double BaseRate { get => baseRate; set => baseRate = value; }

    // Virtual method to calculate rental cost, can be overridden by derived classes
    public virtual double CalculateRentalCost(int duration)
    {
        return baseRate * duration;
    }

    // Method to display vehicle information in different formats
    public void DisplayInfo(string format)
    {
        if (format == "Short")
        {
            Console.WriteLine($"Reg: {registrationNumber}, Model: {model}");
        }
        else if (format == "Full")
        {
            Console.WriteLine($"Registration: {registrationNumber}, Model: {model}, Base Rate: {baseRate:C}/unit");
        }
        else
        {
            Console.WriteLine("Unknown format.");
        }
    }
}
