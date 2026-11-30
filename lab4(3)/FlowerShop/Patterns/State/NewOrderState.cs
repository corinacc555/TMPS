using FlowerShop.Domain;

namespace FlowerShop.Patterns.State;

public class NewOrderState : IOrderState
{
    public string Name => "Nouă";

    public void Next(Order order) => order.ChangeState(new PaidOrderState());

    public void Cancel(Order order) => order.ChangeState(new CancelledOrderState());
}
