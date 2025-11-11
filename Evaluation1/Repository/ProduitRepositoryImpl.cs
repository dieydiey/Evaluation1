using System.Collections.Generic;
using System.Linq;
using Evaluation1.Entity;


namespace Evaluation1.Repository
{ public class ProduitRepository
    {
        private List<Produit> produits = new List<Produit>();

        public void Ajouter(Produit produit)
        {
            produits.Add(produit);
        }

        public List<Produit> Lister()
        {
            return produits;
        }

        public List<Produit> ListerParCategorie(Categorie categorie)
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