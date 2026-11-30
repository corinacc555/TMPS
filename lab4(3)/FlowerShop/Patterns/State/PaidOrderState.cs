using FlowerShop.Domain;

namespace FlowerShop.Patterns.State;

public class PaidOrderState : IOrderState
{
    public string Name => "Plătită";

    public void Next(Order order) => order.ChangeState(new DeliveredOrderState());

    public void Cancel(Order order) => order.ChangeState(new CancelledOrderState());
}
