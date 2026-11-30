using FlowerShop.Domain;

namespace FlowerShop.Creational;

public class RoseBouquetCreator : BouquetCreator
{
    public override IBouquet CreateBouquet() => new Bouquet("Buchet de 7 trandafiri", 350.0);
}
