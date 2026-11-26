using FlowerShop.Domain;
using FlowerShop.Patterns.Adapter;

namespace FlowerShop.Patterns.Facade;

// Facade: o singură metodă simplă care ascunde pașii comenzii
// (plată -> bon -> livrare). Nu conține logică de business, doar deleagă.
public class OrderFacade
{
    private readonly IPaymentProcessor _payment;
    private readonly IReceiptPrinter _receiptPrinter;
    private readonly IDeliveryService _delivery;

    public OrderFacade(IPaymentProcessor payment, IReceiptPrinter receiptPrinter, IDeliveryService delivery)
    {
        _payment = payment;
        _receiptPrinter = receiptPrinter;
        _delivery = delivery;
    }

    public bool PlaceOrder(IBouquet bouquet, string address)
    {
        bool isPaid = _payment.Pay(bouquet.GetPrice());
        if (!isPaid) return false;

        _receiptPrinter.Print(bouquet);
        _delivery.Schedule(bouquet, address);
        return true;
    }
}
