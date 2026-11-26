using FlowerShop.Domain;

namespace FlowerShop.Creational;

public class TulipBouquetCreator : BouquetCreator
{
    public override IBouquet CreateBouquet() => new Bouquet("Buchet de 15 lalele", 300.0);
}
