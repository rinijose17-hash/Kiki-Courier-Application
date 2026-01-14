using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourierApplication.Models
{
    public class Offer
    {
        public int DiscountPercent;
        public double MinWeight, MaxWeight;
        public double MinDistance, MaxDistance;

        public Offer(int discount, double minW, double maxW, double minD, double maxD)
        {
            DiscountPercent = discount;
            MinWeight = minW;
            MaxWeight = maxW;
            MinDistance = minD;
            MaxDistance = maxD;
        }
    }
}
