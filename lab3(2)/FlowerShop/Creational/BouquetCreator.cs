using FlowerShop.Domain;

namespace FlowerShop.Creational;

// Factory Method (din laboratorul cu pattern-uri creaționale):
// fiecare subclasă decide ce buchet de bază creează.
public abstract class BouquetCreator
{
    public abstract IBouquet CreateBouquet();
}
