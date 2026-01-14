using CourierApplication.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class DiscountServiceTests
{
    DiscountService service;

    [TestInitialize]
    public void Setup()
    {
        service = new DiscountService();
    }

    [TestMethod]
    public void OFR001_Should_Apply_10Percent_When_Eligible()
    {
        double cost = 2000;
        double discount = service.CalculateDiscount(cost, "OFR001", 100, 100);

        Assert.AreEqual(200, discount);
    }

    [TestMethod]
    public void OFR001_Should_Not_Apply_When_Weight_Invalid()
    {
        double discount = service.CalculateDiscount(2000, "OFR001", 250, 100);

        Assert.AreEqual(0, discount);
    }

    [TestMethod]
    public void Invalid_Offer_Should_Return_Zero_Discount()
    {
        double discount = service.CalculateDiscount(2000, "INVALID", 100, 100);

        Assert.AreEqual(0, discount);
    }
}
