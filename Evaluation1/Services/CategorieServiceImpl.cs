using System.Collections.Generic;
using Evaluation1.Entity;
using Evaluation1.Repository;
using Evaluation1.Services;

namespace Evaluation.Services
{
    public class CategorieServiceImpl : ICategorieService
    {
        private readonly ICategorieRepository _categorieRepository;

        public CategorieServiceImpl(ICategorieRepository categorieRepository)
        {
            _categorieRepository = categorieRepository;
        }

        public void AjouterCategorie(Categorie categorie)
        {
            _categorieRepository.AjouterCategorie(categorie);
        }

        public List<Categorie> ListerCategories()
        {
            return _categorieRepository.ListerCategories();
        }

        public Categorie RechercherCategorieParId(int id)
        {
            return _categorieRepository.RechercherCategorieParId(id);
        }
    }
}
