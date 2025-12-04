using Microsoft.AspNetCore.Mvc;
using Devoir_Csharp.Services;
using Devoir_Csharp.Models.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace Devoir_Csharp.Controllers
{
    public class ApprovisionnementController : Controller
    {
        private readonly ApprovisionnementService _service;

        public ApprovisionnementController(ApprovisionnementService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var liste = await _service.GetListeApprovisionnementsAsync();
            return View(liste);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Fournisseurs = new SelectList(await _service.GetFournisseursAsync(), "Id", "Nom");
            ViewBag.Articles = new SelectList(await _service.GetArticlesAsync(), "Id", "Nom");
            return View(new ApprovisionnementFormVM { DateApprovisionnement = DateTime.Now });
        }

        [HttpPost]
        public async Task<IActionResult> Create(ApprovisionnementFormVM model)
        {
            if (!ModelState.IsValid || model.LignesSaisies.Count == 0)
            {
                if (model.LignesSaisies.Count == 0)
                {
                    ModelState.AddModelError("", "Veuillez ajouter au moins un article.");
                }
                ViewBag.Fournisseurs = new SelectList(await _service.GetFournisseursAsync(), "Id", "Nom");
                ViewBag.Articles = new SelectList(await _service.GetArticlesAsync(), "Id", "Nom");
                return View(model); 
            }
            try
            {
                await _service.CreerApprovisionnementAsync(model);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Erreur: " + ex.Message);
                ViewBag.Fournisseurs = new SelectList(await _service.GetFournisseursAsync(), "Id", "Nom");
                ViewBag.Articles = new SelectList(await _service.GetArticlesAsync(), "Id", "Nom");
                return View(model);
            }
        }
    }
}