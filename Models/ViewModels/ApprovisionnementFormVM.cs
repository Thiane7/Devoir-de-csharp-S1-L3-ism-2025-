using System.ComponentModel.DataAnnotations;

namespace Devoir_Csharp.Models.ViewModels
{
    public class ApprovisionnementFormVM
    {
        [Required] public DateTime DateApprovisionnement { get; set; } = DateTime.Now;
        [Required] public int FournisseurId { get; set; }
        public string? Observations { get; set; }
        public List<LigneFormVM> LignesSaisies { get; set; } = new List<LigneFormVM>();
    }
    public class LigneFormVM
    {
        public int ArticleId { get; set; }
        public int Quantite { get; set; }
        public decimal PrixUnitaire { get; set; }
    }
}