using CourierApplication.Models;
using System;
using System.Collections.Generic;


namespace CourierApplication.Services
{

    public class DiscountService
    {
        private Dictionary<string, Offer> _offers = new()
    {
        { "OFR001", new Offer(10, 0, 200, 70, 200) },
        { "OFR002", new Offer(7, 100, 250, 10, 150) },
        { "OFR003", new Offer(5, 10, 150, 50, 250) }
    };

        public double CalculateDiscount(double cost, string code, double weight, double distance)
        {
            if (!_offers.ContainsKey(code)) return 0;

            var o = _offers[code];

            if (weight >= o.MinWeight && weight <= o.MaxWeight &&
                distance >= o.MinDistance && distance <= o.MaxDistance)
                return (cost * o.DiscountPercent) / 100;

            return 0;
        }
    }
}
