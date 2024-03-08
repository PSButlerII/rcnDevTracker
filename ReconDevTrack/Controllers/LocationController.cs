using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ReconDevTrack.Areas.Identity.Data;
using ReconDevTrack.Data;
using ReconDevTrack.Models;

namespace ReconDevTrack.Controllers
{
    [Authorize]
    public class LocationController : Controller
    {
        private readonly ReconDevTrackDbContext _dal;
        private readonly UserManager<ReconDevTrackUser> _usermanager;

        public LocationController(ReconDevTrackDbContext idal, UserManager<ReconDevTrackUser> usermanager)
        {
            _dal = idal;
            _usermanager = usermanager;
        }

        // GET: Location
        public IActionResult Index()
        {
            if (TempData["Alert"] != null)
            {
                ViewData["Alert"] = TempData["Alert"];
            }
            return View(GetLocations());
        }

        // GET: Location/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var location = GetLocation((int)id);
            if (location == null)
            {
                return NotFound();
            }

            return View(location);
        }

        // GET: Location/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Location/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Id,Name")] Location location)
        {

            try
            {
                _dal.Locations.Add(location);
                _dal.SaveChanges();
                TempData["Alert"] = "Success! You created a location for: " + location.Name;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewData["Alert"] = "An error occurred: " + ex.Message;
                return View(location);
            }
        }

        public List<Location> GetLocations()
        {
            return _dal.Locations.ToList();
        }

        public Location GetLocation(int id)
        {
            return _dal.Locations.Find(id);
        }


    }

}
