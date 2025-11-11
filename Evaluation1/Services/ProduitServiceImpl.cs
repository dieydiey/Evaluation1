using System.Collections.Generic;
using Evaluation1.Entity;
using Evaluation1.Repository;

namespace Evaluation.Services
{
    public class ProduitServiceImpl : IProduitService
    {
        private readonly IProduitRepository produitRepository;

        public ProduitServiceImpl(IProduitRepository produitRepository)
        {
            this.produitRepository = produitRepository;
        }

        public void AjouterProduit(Produit produit)
        {
            produitRepository.AjouterProduit(produit);
        }

        public List<Produit> ListerProduits()
        {
            return produitRepository.ListerProduits();
        }
        public List<Produit> ListerProduitsParCategorie(Categorie categorie)
        {
            return produitRepository.ListerProduitsParCategorie(categorie);
        }

        public Produit ProduitLePlusCher()
        {
            return produitRepository.ProduitLePlusCher();
        }
    }
}
