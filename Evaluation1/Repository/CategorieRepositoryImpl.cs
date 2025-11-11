using System.Collections.Generic;
using System.Linq;
using Evaluation1.Entity;
using Evaluation1.Repository;

namespace Evaluation1.Repository
{
    public class ProduitRepositoryImpl : IProduitRepository
    {
        private List<Produit> produits = new List<Produit>();

        public void AjouterProduit(Produit produit)
        {
            produits.Add(produit);
        }

        public List<Produit> ListerProduits()
        {
            return produits;
        }

        public List<Produit> ListerProduitsParCategorie(Categorie categorie)
        {
            return produits.Where(p => p.Categorie.Id == categorie.Id).ToList();
        }

        public Produit? ProduitLePlusCher()

        {
            if (produits.Count == 0) return null;
            return produits.OrderByDescending(p => p.Prix).First();
        }
    }
}
