// Car class inheriting from Vehicle
class Car : Vehicle
{
    // Additional property specific to Car
    private double insuranceFee;

    // Constructor to initialize Car properties
    public Car(string reg, string model, double rate, double fee)
        : base(reg, model, rate)
    {
        this.insuranceFee = fee;
    }

    // Override method to calculate rental cost for Car
    public override double CalculateRentalCost(int duration)
    {
        return BaseRate * duration + insuranceFee;
    }
}
