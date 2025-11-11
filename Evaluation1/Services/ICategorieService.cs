using System.Collections.Generic;
using Evaluation1.Entity;

namespace Evaluation1.Services
{
    public interface ICategorieService
    {
        void AjouterCategorie(Categorie categorie);
        List<Categorie> ListerCategories();
        Categorie RechercherCategorieParId(int id);
    }
}