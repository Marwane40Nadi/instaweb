namespace InstaWEBAPI.Model
{
    public class Categorie
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        //les constructeurs
        public Categorie() { }
        public Categorie(string nom, string description)
        {
            Nom = nom;
            Description = description;

        }
        
    }
}
