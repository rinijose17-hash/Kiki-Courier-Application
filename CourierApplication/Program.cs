using CourierApplication.Models;
using CourierApplication.Services;
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var vehicle = new Vehicle { VehicleId = "V1", MaxWeight = 200, MaxSpeed = 50 };

        int packageCount = ReadPositiveInt("Enter number of packages: ");
        double baseCost = ReadPositiveDouble("Enter base delivery cost: ");
        var packages = new List<Package>();

        for (int i = 1; i <= packageCount; i++)
        {
            Console.WriteLine($"\nPackage {i}");

            double weight = ReadPositiveDouble("Enter package weight (kg): ");
            double distance = ReadPositiveDouble("Enter distance (km): ");

            Console.Write("Enter offer code (or NA): ");
            string offerCode = Console.ReadLine()?.Trim().ToUpper() ?? "NA";

            packages.Add(new Package
            {
                Id = $"PKG{i}",
                Weight = weight,
                Distance = distance,
                OfferCode = offerCode,
                BaseCost = baseCost
            });
        }

        var service = new DeliveryService();
        service.Process(packages, vehicle);

        foreach (var p in packages)
            Console.WriteLine($"{p.Id}  Cost:{p.FinalCost}  Time:{p.DeliveryTime} hrs");
    }

    static double ReadPositiveDouble(string message)
    {
        while (true)
        {
            if (!string.IsNullOrEmpty(message))
                Console.Write(message);

            string input = Console.ReadLine();

            if (double.TryParse(input, out double value) && value > 0)
                return value;

            Console.WriteLine("Invalid input. Please enter a positive number.");
        }
    }

    static int ReadPositiveInt(string message)
    {
        while (true)
        {
            if (!string.IsNullOrEmpty(message))
                Console.Write(message);

            string input = Console.ReadLine();

            if (int.TryParse(input, out int value) && value > 0)
                return value;

            Console.WriteLine("Invalid input. Please enter a positive integer.");
        }
    }
}
