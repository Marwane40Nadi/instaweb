namespace InstaWEBAPI.Model
{
    public class Utilisateur
    {
        public int Id { get; set; }
        public string Nom { get; set; } = "";
        public string Prenom { get; set; } = "";
        public string Tel { get; set; } = "";
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Role { get; set; } = "";
        public DateTime DateInscription { get; set; } = DateTime.UtcNow;

        //Constructeur sans parametre
        public Utilisateur () { }
        //Constructeur avec parametre
        public Utilisateur( string nom, string prenom, string tel, string email, string passwordHash, string role, DateTime dateinscription)
        {
            Nom = nom;
            Prenom = prenom;
            Tel = tel;
            Email = email;
            PasswordHash = passwordHash;
            Role = role;
            DateInscription = dateinscription;
        }
    }
}
