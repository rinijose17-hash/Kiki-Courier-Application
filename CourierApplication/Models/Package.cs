using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourierApplication.Models
{
    public class Package
    {
        public string Id { get; set; }
        public double BaseCost { get; set; }
        public string OfferCode { get; set; }
        public double Weight { get; set; }
        public double Distance { get; set; }

        public double Discount { get; set; }
        public double FinalCost { get; set; }
        public double DeliveryTime { get; set; }
    }
}
