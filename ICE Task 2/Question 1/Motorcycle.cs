// Motorcycle class inheriting from Vehicle
class Motorcycle : Vehicle
{
    // Additional properties specific to Motorcycle
    private int discountThreshold;
    private double discountRate;

    // Constructor to initialize Motorcycle properties
    public Motorcycle(string reg, string model, double rate, int threshold, double disc)
        : base(reg, model, rate)
    {
        this.discountThreshold = threshold;
        this.discountRate = disc;
    }

    // Override method to calculate rental cost for Motorcycle
    public override double CalculateRentalCost(int duration)
    {
        double cost = BaseRate * duration;
        if (duration > discountThreshold)
            cost -= cost * discountRate;
        return cost;
    }
}
