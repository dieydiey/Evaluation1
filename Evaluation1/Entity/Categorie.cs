namespace Evaluation1.Entity
{
    public class Categorie
    {
        private static int _idCounter = 0;

        public int Id { get; set; }
        public string Libelle { get; set; }
        public Categorie(string libelle)
        {
            Id = ++_idCounter;
            Libelle = libelle;
        }

        public override string ToString()
        {
            return $"Categorie [Id={Id}, Libelle={Libelle}]";
        }
    
    }
}