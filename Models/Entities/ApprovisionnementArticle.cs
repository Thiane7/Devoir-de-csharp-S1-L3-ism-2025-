namespace Devoir_Csharp.Models.Entities
{
    public class ApprovisionnementArticle
    {
        public int Id { get; set; }
        public int Quantite { get; set; }
        public decimal PrixUnitaire { get; set; }
        public int ArticleId { get; set; }
        public int ApprovisionnementId { get; set; }
        public Article Article { get; set; }
        public Approvisionnement Approvisionnement { get; set; }
        public decimal Montant { get { return Quantite * PrixUnitaire; } }
    }
}