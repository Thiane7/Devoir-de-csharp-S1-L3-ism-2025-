namespace Devoir_Csharp.Models.Entities
{
    public class Article
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public decimal PrixAchatReference { get; set; }
        public decimal PrixVente { get; set; }
        public List<ApprovisionnementArticle> LignesApprovisionnement { get; set; }
    }
}