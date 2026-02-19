using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProjetExam.Models;


namespace ProjetExam.Controllers
{
    public class PharmacienController : Controller
    {
        private readonly ApplicationContext context;

        public PharmacienController(ApplicationContext context)
        {
            this.context = context;
        }
        // GET: PharmacienController
        public ActionResult Index()
        {
            return View(context.Pharmaciens.ToList());
        }

        // GET: PharmacienController/Details/5
        public ActionResult Details(int id)
        {
            Pharmacien pharmacien = context.Pharmaciens.Find(id);
            if (pharmacien == null)
            {
                return RedirectToAction("Index");
            }
            return View(pharmacien);
        }

        // GET: PharmacienController/Create
        public ActionResult Create()
        {
            // Passer la liste des ordonnances à la vue
            ViewBag.Ordonnances = context.Ordonnances
                .Select(o => new SelectListItem
                {
                    Value = o.IdOrdonnance.ToString(),
                    Text = $"Ordonnance #{o.IdOrdonnance} - {o.Date.ToString("dd/MM/yyyy")}"
                }).ToList();

            return View();
        }

        // POST: PharmacienController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Pharmacien pharmacien)
        {
            try
            {
                var query = (from p in context.Pharmaciens
                             where p.IdPharmacien == pharmacien.IdPharmacien
                             select p);
                if (query.Count() > 0)
                {
                    ModelState.AddModelError("", "Pharmacien existe !!!");
                    return View(pharmacien);
                }
                context.Pharmaciens.Add(pharmacien);
                context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PharmacienController/Edit/5
        public ActionResult Edit(int id)
        {
            // Passer la liste des ordonnances à la vue
            ViewBag.Ordonnances = context.Ordonnances
                .Select(o => new SelectListItem
                {
                    Value = o.IdOrdonnance.ToString(),
                    Text = $"Ordonnance #{o.IdOrdonnance} - {o.Date.ToString("dd/MM/yyyy")}"
                }).ToList();

            return View();

        }

        // POST: PharmacienController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Pharmacien pharmacien)
        {
            try
            {
                Pharmacien existingPharmacien = context.Pharmaciens.Find(id);
                if (existingPharmacien == null)
                {
                    return NotFound();
                }

                // Mettre à jour toutes les propriétés modifiables
                existingPharmacien.Nom = pharmacien.Nom;
                existingPharmacien.Prenom = pharmacien.Prenom;
                existingPharmacien.Email = pharmacien.Email;
                existingPharmacien.Adresse = pharmacien.Adresse;
                existingPharmacien.IdOrdonnance = pharmacien.IdOrdonnance;

                context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(pharmacien);
            }
        }

        // GET: PharmacienController/Delete/5
        public ActionResult Delete(int id)
        {
            Pharmacien pharmacien = context.Pharmaciens.Find(id);
            return View();
        }

        // POST: PharmacienController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {

                Pharmacien pharmacien = context.Pharmaciens.Find(id);
                context.Pharmaciens.Remove(pharmacien);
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
