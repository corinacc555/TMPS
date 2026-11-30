using FlowerShop.Domain;

namespace FlowerShop.Patterns.State;

// Stare finală: orice tranziție este interzisă.
public class CancelledOrderState : IOrderState
{
    public string Name => "Anulată";

    public void Next(Order order) =>
        throw new InvalidOperationException("O comandă anulată nu mai poate avansa.");

    public void Cancel(Order order) =>
        throw new InvalidOperationException("Comanda este deja anulată.");
}
