namespace Devoir_Csharp.Models.Entities
{
    public class Fournisseur
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Telephone { get; set; }
        public string Adresse { get; set; }
        public List<Approvisionnement> Approvisionnements { get; set; }
    }
}