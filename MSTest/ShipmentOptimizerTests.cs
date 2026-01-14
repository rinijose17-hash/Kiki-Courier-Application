using CourierApplication.Models;
using CourierApplication.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace MSTest
{
    public class ShipmentOptimizerTests
    {
        [TestMethod]
        public void Shipment_Should_Maximize_Number_Of_Packages()
        {
            var packages = new List<Package>
        {
            new Package { Weight = 50, Distance = 30 },
            new Package { Weight = 75, Distance = 125 },
            new Package { Weight = 110, Distance = 60 },
            new Package { Weight = 175, Distance = 100 }
        };

            var vehicle = new Vehicle { MaxWeight = 200 };
            var optimizer = new ShipmentOptimizer();

            var shipments = optimizer.CreateShipments(packages, vehicle);

            Assert.AreEqual(2, shipments[0].Count);
        }

        [TestMethod]
        public void Shipment_Should_Prefer_Heavier_When_Count_Is_Same()
        {
            var packages = new List<Package>
        {
            new Package { Weight = 50, Distance = 30 },
            new Package { Weight = 60, Distance = 40 },
            new Package { Weight = 70, Distance = 50 }
        };

            var vehicle = new Vehicle { MaxWeight = 110 };
            var optimizer = new ShipmentOptimizer();

            var shipment = optimizer.CreateShipments(packages, vehicle)[0];

            Assert.AreEqual(2, shipment.Count);
            Assert.AreEqual(110, shipment[0].Weight + shipment[1].Weight);
        }
    }
}
