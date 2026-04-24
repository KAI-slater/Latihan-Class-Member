using System;

class Program
{
    static void Main(string[] args)
    {
        PlaneTicket ticket1 = new PlaneTicket
        {
            Origin = "JOGJA",
            Destination = "PKU",
            Cost = 100,
            Currency = "USD"
        };

        PlaneTicket ticket2 = new PlaneTicket
        {
            Origin = "JKT",
            Destination = "PKU",
            Cost = 750000,
            Currency = "IDR"
        };

        ticket1.PrintSummary();
        ticket2.PrintSummary();

        Console.ReadLine();
    }
}