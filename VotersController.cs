using DataAccess.Models;
using DataAccess.Repository;
using Microsoft.AspNetCore.Mvc;



namespace VISApp.Controllers
{
    public class VotersController : Controller
    {
        private readonly IVISRepo _repo;

        // Constructor to initialize repository
        public VotersController(IVISRepo repo)
        {
            _repo = repo;
        }

        // ================================
        // GET: Voters/Index
        // ================================
        public ActionResult Index()
        {
            // Require login
            if (HttpContext.Session.GetString("EmailId") == null)
                return RedirectToAction("Index", "Admin");

            // Get all voters
            var voters = _repo.GetVoterList();
            return View(voters); // returns Views/Voters/Index.cshtml
        }

        // ================================
        // GET: Voters/Create
        // ================================
        [HttpGet]
        public ActionResult Create()
        {
            if (HttpContext.Session.GetString("EmailId") == null)
            {
                return RedirectToAction("Index", "Admin");
            }

            return View(); // just show the form
        }

        // ================================
        // POST: Voters/Create
        // ================================
        [HttpPost]
        public ActionResult Create(DataAccess.Models.Voter voter)
        {
            if (HttpContext.Session.GetString("EmailId") == null)
            {
                return RedirectToAction("Index", "Admin"); // not logged in
            }

            if (ModelState.IsValid)
            {
                bool result = _repo.AddVoter(voter);
                if (result)
                {
                    // Redirect to voter list after success
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.Message = "Something went wrong while adding the voter.";
                }
            }

            // If model validation fails, show form again
            return View(voter);
        }

        // ================================
        // GET: Edit Voter
        // ================================

        // GET: Edit Voter
        [HttpGet]
        public ActionResult Edit(int id)
        {
            if (HttpContext.Session.GetString("EmailId") == null)
                return RedirectToAction("Index", "Admin");

            DataAccess.Models.Voter find = _repo.FindByPK(id);

            if (find == null)
                return View("Error");

            // Pass the DataAccess.Models.Voter directly
            return View(find);
        }



        [HttpPost]
        public ActionResult Edit(DataAccess.Models.Voter voter)
        {
            if (HttpContext.Session.GetString("EmailId") == null)
                return RedirectToAction("Index", "Admin");

            bool result = _repo.UpdateVoter(voter);
            if (!result)
                return View("Error"); // Must use return

            return RedirectToAction("Index");
        }

        // ================================
        // GET: Details Voter
        // ================================
        [HttpGet]
        public ActionResult Details(int id)
        {
            // Require login
            if (HttpContext.Session.GetString("EmailId") == null)
            {
                return RedirectToAction("Index", "Admin");
            }

            // Find voter by primary key
            DataAccess.Models.Voter find = _repo.FindByPK(id);

            if (find == null)
            {
                return View("Error"); // handle not found
            }

            return View(find); // pass voter to Details view
        }


        // GET: Voters/Delete/5
        [HttpGet]
        public ActionResult Delete(int id)
        {
            if (HttpContext.Session.GetString("EmailId") == null)
                return RedirectToAction("Index", "Admin");

            var voter = _repo.FindByPK(id);
            if (voter == null)
                return View("Error");

            return View(voter); // This will open the Delete.cshtml page
        }

        // POST: Voters/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (HttpContext.Session.GetString("EmailId") == null)
                return RedirectToAction("Index", "Admin");

            bool result = _repo.DeleteVoter(id);
            if (!result)
                return View("Error");

            return RedirectToAction("Index"); // back to voter list after deletion
        }

        //Search Voters by Name

        [HttpGet]
        public ActionResult Search()
        {
            if (HttpContext.Session.GetString("EmailId") == null)
                return RedirectToAction("Index", "Admin");

            return View(); // just show the search form
        }

        // POST: Voters/Search
        [HttpPost]
        public ActionResult Search(string searchTerm)
        {
            if (HttpContext.Session.GetString("EmailId") == null)
                return RedirectToAction("Index", "Admin");

            var result = _repo.FindVotersByName(searchTerm); // use repository method

            return View("SearchResults", result); // show results
        }

    }
}
