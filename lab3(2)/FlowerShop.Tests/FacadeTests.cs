using FlowerShop.Domain;
using FlowerShop.Patterns.Adapter;
using FlowerShop.Patterns.Facade;

namespace FlowerShop.Tests;

public class FacadeTests
{
    // Stub-uri care doar notează ce pas a fost apelat.
    private class PaymentStub(List<string> calls, bool isSuccessful) : IPaymentProcessor
    {
        public bool Pay(double amountInLei)
        {
            calls.Add("pay");
            return isSuccessful;
        }
    }

    private class ReceiptPrinterStub(List<string> calls) : IReceiptPrinter
    {
        public void Print(IBouquet bouquet) => calls.Add("print");
    }

    private class DeliveryStub(List<string> calls) : IDeliveryService
    {
        public void Schedule(IBouquet bouquet, string address) => calls.Add("deliver");
    }

    private static OrderFacade CreateFacade(List<string> calls, bool isPaymentSuccessful) =>
        new(new PaymentStub(calls, isPaymentSuccessful), new ReceiptPrinterStub(calls), new DeliveryStub(calls));

    [Fact]
    public void PlaceOrder_PaymentSucceeds_CallsSubsystemsInRightOrder()
    {
        var calls = new List<string>();

        bool result = CreateFacade(calls, isPaymentSuccessful: true).PlaceOrder(new Bouquet("Test", 100), "adresa");

        Assert.True(result);
        Assert.Equal(["pay", "print", "deliver"], calls);
    }

    [Fact]
    public void PlaceOrder_PaymentFails_DoesNotPrintOrDeliver()
    {
        var calls = new List<string>();

        bool result = CreateFacade(calls, isPaymentSuccessful: false).PlaceOrder(new Bouquet("Test", 100), "adresa");

        Assert.False(result);
        Assert.Equal(["pay"], calls);
    }
}
