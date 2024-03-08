using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReconDevTrack.Areas.Identity.Data;
using ReconDevTrack.Data;
using ReconDevTrack.Helpers;
using ReconDevTrack.Models;
using System.Diagnostics;
using System.Security.Claims;
using Event = ReconDevTrack.Models.Event;

namespace ReconDevTrack.Controllers
{
    public class MyCalendarController : Controller
    {

        private readonly ILogger<MyCalendarController> _logger;
        private readonly ReconDevTrackDbContext _dbContext;
        private readonly UserManager<ReconDevTrackUser> _usermanager;
        public MyCalendarController(ILogger<MyCalendarController> logger, ReconDevTrackDbContext dbContext, UserManager<ReconDevTrackUser> usermanager)
        {
            _logger = logger;
            _dbContext = dbContext;
            _usermanager = usermanager;
        }


        public IActionResult Index()
        {

            List<Event> adminEvents = _dbContext.Events.Where(e => e.IsAdministratorEvent).ToList();

            ViewData["Resources"] = JSONListHelper.GetResourceListJSONString(GetLocations());
            ViewData["Events"] = JSONListHelper.GetEventListJSONString(adminEvents);
            return View();
        }


        public IActionResult MyCalendar(string userid)
        {
            userid = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Get user events
            List<Event> userEvents = _dbContext.Events.Where(e => e.User.Id == userid).ToList();
            _logger.LogInformation($"User ID: {userid}");
            Console.WriteLine($"User ID: {userid}");

            // Get administrator events
            List<Event> adminEvents = _dbContext.Events.Where(e => e.IsAdministratorEvent).ToList();


            ViewData["Resources"] = JSONListHelper.GetResourceListJSONString(GetLocations());
            ViewData["Events"] = JSONListHelper.GetEventListJSONString(GetMyEvents(userid));
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public ViewResult PageNotFound()
        {
            Response.StatusCode = 404;
            return View();
        }

        public List<Event> GetEvents()
        {
            return _dbContext.Events.ToList();
        }

        public List<Event> GetMyEvents(string userid)
        {
            return _dbContext.Events.Where(x => x.User.Id == userid).ToList();
        }

        public List<Event> GetMyEvent()
        {
            return _dbContext.Events.Where(x => x.IsAdministratorEvent).ToList();
        }

        public Event GetEvent(int id)
        {
            return _dbContext.Events.FirstOrDefault(x => x.Id == id);
        }

        public void CreateEvent(IFormCollection form)
        {
            var locname = form["Location"].ToString();
            var user = _dbContext.Users.FirstOrDefault(x => x.Id == form["UserId"].ToString());
            var newevent = new Event(form, _dbContext.Locations.FirstOrDefault(x => x.Name.ToString() == locname), user);
            _dbContext.Events.Add(newevent);
            _dbContext.SaveChanges();
        }

        public void UpdateEvent(IFormCollection form)
        {
            var locname = form["Location"].ToString();
            var eventid = int.Parse(form["Event.Id"]);
            var myevent = _dbContext.Events.FirstOrDefault(x => x.Id == eventid);
            var location = _dbContext.Locations.FirstOrDefault(x => x.Name.ToString() == locname);
            var user = _dbContext.Users.FirstOrDefault(x => x.Id == form["UserId"].ToString());
            myevent.UpdateEvent(form, location, user);
            _dbContext.Entry(myevent).State = EntityState.Modified;
            _dbContext.SaveChanges();
        }

        public void DeleteEvent(int id)
        {
            var myevent = _dbContext.Events.Find(id);
            _dbContext.Events.Remove(myevent);
            _dbContext.SaveChanges();
        }

        public List<Location> GetLocations()
        {
            return _dbContext.Locations.ToList();
        }

        public Location GetLocation(int id)
        {
            return _dbContext.Locations.Find(id);
        }

        public void CreateLocation(Location location)
        {
            _dbContext.Locations.Add(location);
            _dbContext.SaveChanges();
        }


    }
}
