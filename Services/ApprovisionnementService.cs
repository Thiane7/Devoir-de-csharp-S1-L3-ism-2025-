using Devoir_Csharp.Data;
using Devoir_Csharp.Models.Entities;
using Devoir_Csharp.Models.Enums;
using Devoir_Csharp.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Devoir_Csharp.Services
{
    public class ApprovisionnementService
    {
        private readonly ApplicationDbContext _context;

        public ApprovisionnementService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Fournisseur>> GetFournisseursAsync() 
        {
            if (!await _context.Fournisseurs.AnyAsync())
            {
                _context.Fournisseurs.AddRange(new List<Fournisseur> { 
                    new Fournisseur { Nom = "Textiles Dakar SARL" }, 
                    new Fournisseur { Nom = "Mercerie Centrale" }
                });
                await _context.SaveChangesAsync();
            }
            return await _context.Fournisseurs.AsNoTracking().ToListAsync();
        }

        public async Task<List<Article>> GetArticlesAsync() 
        {
            if (!await _context.Articles.AnyAsync())
            {
                _context.Articles.AddRange(new List<Article> { 
                    new Article { Nom = "Tissu Coton Bleu", PrixAchatReference = 500.00m }, 
                    new Article { Nom = "Fil Polyester Noir", PrixAchatReference = 100.00m }
                });
                await _context.SaveChangesAsync();
            }
            return await _context.Articles.AsNoTracking().ToListAsync();
        }

        public async Task<Approvisionnement> CreerApprovisionnementAsync(ApprovisionnementFormVM model)
        {
            if (model.LignesSaisies == null || model.LignesSaisies.Count == 0)
            {
                throw new ArgumentException("L'approvisionnement doit contenir au moins un article.");
            }

            int currentYear = DateTime.Now.Year;
            int lastRefNumber = await _context.Approvisionnements
                .Where(a => a.DateApprovisionnement.Year == currentYear)
                .CountAsync(); 
            string newReference = $"APP-{currentYear}-{(lastRefNumber + 1):D3}";

            var nouvelAprov = new Approvisionnement
            {
                Reference = newReference,
                DateApprovisionnement = model.DateApprovisionnement.Date,
                FournisseurId = model.FournisseurId,
                Observations = model.Observations,
                Statut = StatutApprovisionnement.EnAttente, 
                Lignes = model.LignesSaisies.Select(l => new ApprovisionnementArticle
                {
                    ArticleId = l.ArticleId,
                    Quantite = l.Quantite,
                    PrixUnitaire = l.PrixUnitaire
                }).ToList()
            };

            _context.Approvisionnements.Add(nouvelAprov);
            await _context.SaveChangesAsync();
            return nouvelAprov;
        }

        public async Task<List<ApprovisionnementListVM>> GetListeApprovisionnementsAsync()
        {
            return await _context.Approvisionnements
                .Include(a => a.Fournisseur) 
                .Include(a => a.Lignes) 
                .OrderByDescending(a => a.DateApprovisionnement)
                .Select(a => new ApprovisionnementListVM
                {
                    Reference = a.Reference,
                    Date = a.DateApprovisionnement,
                    FournisseurNom = a.Fournisseur.Nom,
                    NombreArticles = a.Lignes.Count,
                    MontantTotal = a.MontantTotal,
                    Statut = a.Statut.ToString(),
                    Id = a.Id 
                })
                .ToListAsync();
        }
    }
}