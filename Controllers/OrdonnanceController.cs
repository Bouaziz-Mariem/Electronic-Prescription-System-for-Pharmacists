using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjetExam.Models;


namespace ProjetExam.Controllers
{
    public class OrdonnanceController : Controller
    {
        private readonly ApplicationContext context;

        public OrdonnanceController(ApplicationContext context)
        {
            this.context = context;
        }
        // GET: OrdonnanceController
        public ActionResult Index()
        {
            return View(context.Ordonnances.ToList());
        }

        // GET: OrdonnanceController/Details/5
        public ActionResult Details(int id)
        {
            Ordonnance ordonnance = context.Ordonnances.Find(id);
            if (ordonnance == null)
            {
                return RedirectToAction("Index"); // ou return View("NotFound");
            }
            return View(ordonnance);
        }

        // GET: OrdonnanceController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: OrdonnanceController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Ordonnance ordonnance)
        {
            try
            {
                var query = (from o in context.Ordonnances
                             where o.IdOrdonnance == ordonnance.IdOrdonnance
                             select o);
                if (query.Count() > 0)
                {
                    ModelState.AddModelError("", "Ordonnance existe !!!");
                    return View(ordonnance);
                }
                context.Ordonnances.Add(ordonnance);
                context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: OrdonnanceController/Edit/5
        public ActionResult Edit(int id)
        {
            Ordonnance ordonnance = context.Ordonnances.Find(id);
            return View(ordonnance);
        }

        // POST: OrdonnanceController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Ordonnance ordonnance)
        {
            try
            {
                Ordonnance existingOrdonnance = context.Ordonnances.Find(id);
                if (existingOrdonnance == null)
                {
                    return NotFound();
                }

                // Mettre à jour la propriété Date (la seule propriété modifiable)
                existingOrdonnance.Date = ordonnance.Date;

                context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(ordonnance);
            }
        }

        // GET: OrdonnanceController/Delete/5
        public ActionResult Delete(int id)
        {
            Ordonnance ordonnance = context.Ordonnances.Find(id);
            return View();
        }

        // POST: OrdonnanceController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {

                Ordonnance ordonnance = context.Ordonnances.Find(id);
                context.Ordonnances.Remove(ordonnance);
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
