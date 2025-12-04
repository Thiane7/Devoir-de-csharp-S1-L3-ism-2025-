namespace Devoir_Csharp.Models.ViewModels
{
    public class ApprovisionnementListVM
    {
        public int Id { get; set; }
        public string Reference { get; set; }
        public DateTime Date { get; set; }
        public string FournisseurNom { get; set; }
        public int NombreArticles { get; set; }
        public decimal MontantTotal { get; set; }
        public string Statut { get; set; }
    }
}