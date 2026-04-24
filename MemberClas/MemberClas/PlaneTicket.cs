using System;

class PlaneTicket
{
    public string Origin { get; set; }
    public string Destination { get; set; }
    public double Cost { get; set; }
    public string Currency { get; set; }

    public void PrintSummary()
    {
        Console.WriteLine($"Origin: {Origin}");
        Console.WriteLine($"Destination: {Destination}");
        Console.WriteLine($"Cost: {Cost} ({Currency})");

        if (Currency == "USD")
        {
            double rupiah = Cost * 15000;
            Console.WriteLine($"Convert to Rupiah: {rupiah}");
        }
        else if (Currency == "IDR")
        {
            double dollar = Cost / 15000;
            Console.WriteLine($"Convert to Dollar: {dollar}");
        }

        Console.WriteLine();
    }
}