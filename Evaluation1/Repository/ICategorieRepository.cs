using System.Collections.Generic;
using Evaluation1.Entity;
namespace Evaluation1.Repository
{ public interface ICategorieRepository
    {
        void AjouterCategorie(Categorie categorie);
        List<Categorie> ListerCategories();
        Categorie RechercherCategorieParId(int id);
    }
}