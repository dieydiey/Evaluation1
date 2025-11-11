using System.Collections.Generic;
using Evaluation1.Entity;
namespace Evaluation1.Repository
{
    public interface IProduitRepository
    {
        void AjouterProduit(Produit produit);
        List<Produit> ListerProduits();
        List<Produit> ListerProduitsParCategorie(Categorie categorie);
        Produit ProduitLePlusCher();
    }
}