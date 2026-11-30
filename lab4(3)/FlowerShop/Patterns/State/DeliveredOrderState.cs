using FlowerShop.Domain;

namespace FlowerShop.Patterns.State;

// Stare finală: orice tranziție este interzisă.
public class DeliveredOrderState : IOrderState
{
    public string Name => "Livrată";

    public void Next(Order order) =>
        throw new InvalidOperationException("Comanda este deja livrată.");

    public void Cancel(Order order) =>
        throw new InvalidOperationException("O comandă livrată nu mai poate fi anulată.");
}
