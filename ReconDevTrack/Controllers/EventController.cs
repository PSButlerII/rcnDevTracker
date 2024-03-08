using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReconDevTrack.Areas.Identity.Data;
using ReconDevTrack.Data;
using ReconDevTrack.Models;
using System.Security.Claims;

namespace ReconDevTrack.Controllers
{
    [Authorize]
    public class EventController : Controller
    {
        private readonly ReconDevTrackDbContext _dal;
        private readonly UserManager<ReconDevTrackUser> _usermanager;

        public EventController(ReconDevTrackDbContext dal, UserManager<ReconDevTrackUser> usermanager)
        {
            _dal = dal;
            _usermanager = usermanager;
        }

        // GET: Event
        public IActionResult Index()
        {
            if (TempData["Alert"] != null)
            {
                ViewData["Alert"] = TempData["Alert"];
            }
            return View(GetMyEvents(User.FindFirstValue(ClaimTypes.NameIdentifier)));
        }

        // GET: Event/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var @event = GetEvent((int)id);
            if (@event == null)
            {
                return NotFound();
            }

            return View(@event);
        }

        // GET: Event/Create

        public IActionResult Create()
        {
            return View(new EventViewModel(GetLocations(), User.FindFirstValue(ClaimTypes.NameIdentifier)));
        }

        // POST: Event/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EventViewModel vm, IFormCollection form)
        {

            try
            {
                var locname = form["Location"].ToString();
                var user = _usermanager.GetUserAsync(User).Result;
                var location = _dal.Locations.FirstOrDefault(x => x.Name == locname);
                if (user == null)
                {
                    ModelState.AddModelError("", "User not found");
                    return View(vm);
                }
                if (location == null)
                {
                    ModelState.AddModelError("", "Location not found");
                    return View(vm);
                }
                var newevent = new Event(form, location, user);
                _dal.Events.Add(newevent);
                await _dal.SaveChangesAsync();
                TempData["Alert"] = "Success! You created a new event for: " + form["Event.Name"];
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(vm);
            }
        }


        // GET: Event/Edit/5
        //[UserAccessOnly]
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var @event = GetEvent((int)id);
            if (@event == null)
            {
                return NotFound();
            }
            var vm = new EventViewModel(@event, GetLocations(), User.FindFirstValue(ClaimTypes.NameIdentifier));
            return View(vm);
        }

        // POST: Event/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormCollection form)
        {
            try
            {
                UpdateEvent(form);
                TempData["Alert"] = "Success! You modified an event for: " + form["Event.Name"];
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewData["Alert"] = "An error occurred: " + ex.Message;
                var vm = new EventViewModel(GetEvent(id), GetLocations(), User.FindFirstValue(ClaimTypes.NameIdentifier));
                return View(vm);
            }
        }

        // GET: Event/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var @event = GetEvent((int)id);
            if (@event == null)
            {
                return NotFound();
            }

            return View(@event);
        }

        // POST: Event/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            DeleteEvent(id);
            TempData["Alert"] = "You deleted an event.";
            return RedirectToAction(nameof(Index));
        }


        public List<Event> GetEvents()
        {
            return _dal.Events.ToList();
        }

        public List<Event> GetMyEvents(string userid)
        {
            return _dal.Events.Where(x => x.User.Id == userid).ToList();
        }

        public Event GetEvent(int id)
        {
            return _dal.Events.FirstOrDefault(x => x.Id == id);
        }


        public void UpdateEvent(IFormCollection form)
        {
            var locname = form["Location"].ToString();
            var eventid = int.Parse(form["Event.Id"]);
            var myevent = _dal.Events.FirstOrDefault(x => x.Id == eventid);
            var location = _dal.Locations.FirstOrDefault(x => x.Name.ToString() == locname);
            var user = _dal.Users.FirstOrDefault(x => x.Id == form["UserId"].ToString());
            myevent.UpdateEvent(form, location, user);
            _dal.Entry(myevent).State = EntityState.Modified;
            _dal.SaveChanges();
        }

        public void DeleteEvent(int id)
        {
            var myevent = _dal.Events.Find(id);
            _dal.Events.Remove(myevent);
            _dal.SaveChanges();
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
