using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjetExam.Models;


namespace ProjetExam.Controllers
{
    public class MedicamentController : Controller
    {
        private readonly ApplicationContext context;

        public MedicamentController(ApplicationContext context)
        {
            this.context = context;
        }
        // GET: MedicamentController
        public ActionResult Index()
        {
            return View(context.Medicaments.ToList());
        }

        // GET: MedicamentController/Details/5
        public ActionResult Details(int id)
        {
            Medicament medicament = context.Medicaments.Find(id);
            if (medicament == null)
            {
                return RedirectToAction("Index");
            }
            return View(medicament);
        }

        // GET: MedicamentController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MedicamentController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Medicament medicament)
        {
            try
            {
                var query = (from m in context.Medicaments
                             where m.IdMedicament == medicament.IdMedicament
                             select m);
                if (query.Count() > 0)
                {
                    ModelState.AddModelError("", "Medicament existe !!!");
                    return View(medicament);
                }
                context.Medicaments.Add(medicament);
                context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MedicamentController/Edit/5
        public ActionResult Edit(int id)
        {
            Medicament medicament = context.Medicaments.Find(id);
            return View(medicament);
        }

        // POST: MedicamentController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Medicament medicament)
        {
            try
            {
                Medicament existingMedicament = context.Medicaments.Find(id);
                if (existingMedicament == null)
                {
                    return NotFound();
                }

                // Mettre à jour TOUTES les propriétés modifiables
                existingMedicament.NomCommercial = medicament.NomCommercial;
                existingMedicament.Dosage = medicament.Dosage;
                existingMedicament.QuantiteDispo = medicament.QuantiteDispo;
                // Ajoutez d'autres propriétés si nécessaire

                context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(medicament);
            }
        }

        // GET: MedicamentController/Delete/5
        public ActionResult Delete(int id)
        {
            Medicament medicament = context.Medicaments.Find(id);
            return View();
        }

        // POST: MedicamentController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {

                Medicament medicament = context.Medicaments.Find(id);
                context.Medicaments.Remove(medicament);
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
