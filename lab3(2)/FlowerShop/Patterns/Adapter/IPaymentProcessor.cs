namespace FlowerShop.Patterns.Adapter;

// Target: interfața pe care o așteaptă aplicația noastră.
public interface IPaymentProcessor
{
    bool Pay(double amountInLei);
}
