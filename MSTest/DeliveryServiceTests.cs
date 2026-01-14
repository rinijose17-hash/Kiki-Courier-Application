using CourierApplication.Models;
using CourierApplication.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class DeliveryServiceTests
{
    [TestMethod]
    public void Delivery_Cost_Discount_And_Time_Should_Be_Correct()
    {
        var packages = new List<Package>
        {
            new Package
            {
                BaseCost = 100,
                Weight = 150,
                Distance = 100,
                OfferCode = "OFR002"
            }
        };

        var vehicle = new Vehicle
        {
            MaxWeight = 200,
            MaxSpeed = 50
        };

        var service = new DeliveryService();
        service.Process(packages, vehicle);

        // Cost = 100 + (150*10) + (100*5) = 2100
        // Discount = 7% → 147
        Assert.AreEqual(147, packages[0].Discount);
        Assert.AreEqual(1953, packages[0].FinalCost);
        Assert.AreEqual(2, packages[0].DeliveryTime);
    }

    [TestMethod]
    public void Multiple_Shipments_Should_Accumulate_Time()
    {
        var packages = new List<Package>
        {
            new Package{ BaseCost=100, Weight=50, Distance=30, OfferCode = "OFR001" },
            new Package{ BaseCost=100, Weight=75, Distance=125, OfferCode = "OFR01" },
            new Package{ BaseCost=100, Weight=110, Distance=60, OfferCode = "OFR001" }
        };

        var vehicle = new Vehicle
        {
            MaxWeight = 200,
            MaxSpeed = 50
        };

        var service = new DeliveryService();
        service.Process(packages, vehicle);

        Assert.IsTrue(packages[0].DeliveryTime > packages[1].DeliveryTime);
    }
}
