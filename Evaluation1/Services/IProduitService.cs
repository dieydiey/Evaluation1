using System.Collections.Generic;
using Evaluation1.Entity;

namespace Evaluation.Services
{
    public interface IProduitService
    {
        void AjouterProduit(Produit produit);
        List<Produit> ListerProduits();
        List<Produit> ListerProduitsParCategorie(Categorie categorie);
        Produit ProduitLePlusCher();
    }
}
