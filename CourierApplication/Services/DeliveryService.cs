using CourierApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourierApplication.Services
{
    public class DeliveryService
    {
        DiscountService _discount = new();
        ShipmentOptimizer _optimizer = new();

        public void Process(List<Package> packages, Vehicle vehicle)
        {
            var shipments = _optimizer.CreateShipments(packages, vehicle);
            double time = 0;

            foreach (var ship in shipments)
            {
                double trip = ship.Max(p => p.Distance) / vehicle.MaxSpeed;

                foreach (var p in ship)
                {
                    double cost = p.BaseCost + (p.Weight * 10) + (p.Distance * 5);
                    p.Discount = _discount.CalculateDiscount(cost, p.OfferCode, p.Weight, p.Distance);
                    p.FinalCost = cost - p.Discount;
                    p.DeliveryTime = time + trip;
                }

                time += trip * 2; // return
            }
        }
    }

}
