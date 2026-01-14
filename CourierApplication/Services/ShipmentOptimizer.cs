using CourierApplication.Models;
using System.Collections.Generic;
using System.Linq;


namespace CourierApplication.Services
{
    public class ShipmentOptimizer
    {
        public List<List<Package>> CreateShipments(List<Package> packages, Vehicle vehicle)
        {
            var remaining = new List<Package>(packages);
            var shipments = new List<List<Package>>();

            while (remaining.Any())
            {
                var best = FindBestShipment(remaining, vehicle.MaxWeight);
                shipments.Add(best);
                foreach (var p in best) remaining.Remove(p);
            }

            return shipments;
        }

        private List<Package> FindBestShipment(
    List<Package> packages,
    double maxWeight)
        {
            var validShipments = new List<List<Package>>();

            Generate(packages, 0, new List<Package>(), 0, maxWeight, validShipments);

            // Remove empty shipments explicitly
            validShipments = validShipments
                .Where(s => s.Any())
                .ToList();

            // No shipment possible
            if (!validShipments.Any())
                return new List<Package>();

            return validShipments
                .OrderByDescending(s => s.Count)
                .ThenByDescending(s => s.Sum(p => p.Weight))
                .ThenBy(s => s.Max(p => p.Distance)) 
                .First();
        }

        private void Generate(List<Package> packages, int index, List<Package> current,
            double weight, double maxWeight, List<List<Package>> result)
        {
            if (weight <= maxWeight)
                result.Add(new List<Package>(current));
            else
                return;

            for (int i = index; i < packages.Count; i++)
            {
                current.Add(packages[i]);
                Generate(packages, i + 1, current, weight + packages[i].Weight, maxWeight, result);
                current.RemoveAt(current.Count - 1);
            }
        }
    }
}
