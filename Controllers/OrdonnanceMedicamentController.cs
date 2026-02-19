using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProjetExam.Models;


namespace ProjetExam.Controllers
{
    public class OrdonnanceMedicamentController : Controller
    {
        private readonly ApplicationContext context;

        public OrdonnanceMedicamentController(ApplicationContext context)
        {
            this.context = context;
        }
        // GET: OrdonnanceMedicamentController
        public ActionResult Index()
        {
            return View(context.OrdonnanceMedicaments.ToList());
        }

        // GET: OrdonnanceMedicamentController/Details/5
        public ActionResult Details(int id)
        {
            var om = context.OrdonnanceMedicaments.Find(id);
            if (om == null)
                return RedirectToAction("Index");
            return View(om);
        }

        // GET: OrdonnanceMedicamentController/Create
        public ActionResult Create()
        {
            ViewBag.IdOrdonnance = new SelectList(context.Ordonnances, "IdOrdonnance", "IdOrdonnance");
            ViewBag.IdMedicament = new SelectList(context.Medicaments, "IdMedicament", "Nom");

            return View();
        }

        // POST: OrdonnanceMedicamentController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(OrdonnanceMedicament ordonnanceMedicament)
        {
            try
            {
                var exists = context.OrdonnanceMedicaments
                    .Any(om => om.IdOrdonnance == ordonnanceMedicament.IdOrdonnance && om.IdMedicament == ordonnanceMedicament.IdMedicament);

                if (exists)
                {
                    ModelState.AddModelError("", "Cette combinaison ordonnance-médicament existe déjà.");
                    ViewBag.IdOrdonnance = new SelectList(context.Ordonnances, "IdOrdonnance", "IdOrdonnance");
                    ViewBag.IdMedicament = new SelectList(context.Medicaments, "IdMedicament", "Nom");
                    return View(ordonnanceMedicament);
                }

                context.OrdonnanceMedicaments.Add(ordonnanceMedicament);
                context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
        // GET: OrdonnanceMedicamentController/Edit/5
        public ActionResult Edit(int id)
        {
            var ordonnanceMedicament = context.OrdonnanceMedicaments.Find(id);
            if (ordonnanceMedicament == null)
                return NotFound();

            ViewBag.IdOrdonnance = new SelectList(context.Ordonnances, "IdOrdonnance", "IdOrdonnance");
            ViewBag.IdMedicament = new SelectList(context.Medicaments, "IdMedicament", "Nom");

            return View(ordonnanceMedicament);
        }

        // POST: OrdonnanceMedicamentController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, OrdonnanceMedicament ordonnanceMedicament)
        {
            try
            {
                var existing = context.OrdonnanceMedicaments.Find(id);
                if (existing == null)
                    return NotFound();

                existing.QuantitePrescrite = ordonnanceMedicament.QuantitePrescrite;
                existing.IdOrdonnance = ordonnanceMedicament.IdOrdonnance;
                existing.IdMedicament = ordonnanceMedicament.IdMedicament;

                context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(ordonnanceMedicament);
            }
        }
        // GET: OrdonnanceMedicamentController/Delete/5
        public ActionResult Delete(int id)
        {
            var ordonnanceMedicament = context.OrdonnanceMedicaments.Find(id);
            if (ordonnanceMedicament == null)
                return NotFound();

            return View(ordonnanceMedicament);
        }

        // POST: OrdonnanceMedicamentController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                var ordonnanceMedicament = context.OrdonnanceMedicaments.Find(id);
                if (ordonnanceMedicament == null)
                    return NotFound();

                context.OrdonnanceMedicaments.Remove(ordonnanceMedicament);
                context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
    

