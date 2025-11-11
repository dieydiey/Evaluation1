
namespace Evaluation1.Entity;

public class Produit
{
    private static int _idCounter = 0;

    public int Id { get; set; }
    public string Libelle { get; set; }
    public double  Prix { get; set; }
    public int QteStock { get; set; }
    public Categorie Categorie { get; set; }

    public Produit(string nom, double prix,int qteStock, Categorie categorie)
    {
        Id = ++_idCounter;
        Libelle = nom;
        Prix = prix;
        QteStock = qteStock;
        Categorie = categorie;
    }

    public override string ToString()
    {
        return $"Produit [Id={Id}, Libelle={Libelle}, Prix={Prix}, QteStock={QteStock}, Categorie={Categorie.Libelle}]";
    }

    internal void Add(Produit produit)
    {
        throw new NotImplementedException();
    }
}
