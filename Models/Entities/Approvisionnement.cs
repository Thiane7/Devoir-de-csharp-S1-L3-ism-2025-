using Devoir_Csharp.Models.Enums;

namespace Devoir_Csharp.Models.Entities
{
    public class Approvisionnement
    {
        public int Id { get; set; }
        public string Reference { get; set; }
        public DateTime DateApprovisionnement { get; set; }
        public string? Observations { get; set; }
        public int FournisseurId { get; set; }
        public StatutApprovisionnement Statut { get; set; }
        public List<ApprovisionnementArticle> Lignes { get; set; } = new List<ApprovisionnementArticle>();
        public Fournisseur Fournisseur { get; set; }
        
        public decimal MontantTotal
        {
            get { return Lignes.Sum(l => l.Quantite * l.PrixUnitaire); }
        }
    }
}