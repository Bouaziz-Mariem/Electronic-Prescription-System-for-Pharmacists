using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProjetExam.Models;
using ProjetExam.Models.DAO;

namespace ProjetExam.Controllers
{
    public class PatientController : Controller
    {
        PatientDAO patientDAO;
        private readonly ApplicationContext context;
        public PatientController(IConfiguration configuration, ApplicationContext context)
        {
            patientDAO = new PatientDAO(configuration);
            this.context = context;

        }
        // GET: PatientController
        public ActionResult Index()
        {
            return View(context.Patients.ToList());
        }

        // GET: PatientController/Details/5
        public ActionResult Details(int id)
        {
            Patient patient = context.Patients.Find(id);
            if (patient == null)
            {
                return NotFound();
            }
            return View(patient);
        }


        // GET: PatientController/Create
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

        // POST: PatientController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Patient patient)
        {
            try
            {
                var query = (from p in context.Patients
                             where p.IdPatient == patient.IdPatient
                             select p);
                if (query.Count() > 0)
                {
                    ModelState.AddModelError("", "Patient existe !!!");
                    return View(patient);
                }
                context.Patients.Add(patient);
                context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PatientController/Edit/5
        public ActionResult Edit(int id)
        {
            Patient patient = context.Patients.Find(id);
            if (patient == null)
            {
                return NotFound();
            }

            // Passer la liste des ordonnances pour la liste déroulante
            ViewBag.Ordonnances = context.Ordonnances
                .Select(o => new SelectListItem
                {
                    Value = o.IdOrdonnance.ToString(),
                    Text = $"Ordonnance #{o.IdOrdonnance} - {o.Date.ToString("dd/MM/yyyy")}"
                }).ToList();

            return View(patient);
        }

        // POST: PatientController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Patient patient)
        {
            try
            {
                if (id != patient.IdPatient)
                {
                    return BadRequest();
                }

                Patient existingPatient = context.Patients.Find(id);
                if (existingPatient == null)
                {
                    return NotFound();
                }

                // Mettre à jour toutes les propriétés
                existingPatient.Nom = patient.Nom;
                existingPatient.Prenom = patient.Prenom;
                existingPatient.DateNaissance = patient.DateNaissance;
                existingPatient.Adresse = patient.Adresse;
                existingPatient.IdOrdonnance = patient.IdOrdonnance;

                context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                // Recharger la liste des ordonnances en cas d'erreur
                ViewBag.Ordonnances = context.Ordonnances
                    .Select(o => new SelectListItem
                    {
                        Value = o.IdOrdonnance.ToString(),
                        Text = $"Ordonnance #{o.IdOrdonnance} - {o.Date.ToString("dd/MM/yyyy")}"
                    }).ToList();

                return View(patient);
            }
        }

        // GET: PatientController/Delete/5
        public ActionResult Delete(int id)
        {
            Patient patient = context.Patients.Find(id);
            if (patient == null)
            {
                return NotFound();
            }
            return View(patient);
        }

        // POST: PatientController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                Patient patient = context.Patients.Find(id);
                if (patient != null)
                {
                    context.Patients.Remove(patient);
                    context.SaveChanges();
                }
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
