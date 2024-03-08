using Microsoft.AspNetCore.Mvc.Rendering;


namespace ReconDevTrack.Models
{
    public class EventViewModel
    {
        public Event Event { get; set; }
        public List<SelectListItem> Location = new List<SelectListItem>();
        public bool IsAdministrator { get; set; }
        public string LocationName { get; set; }
        public string UserId { get; set; }

        public EventViewModel(Event myevent, List<Location> locations, string userid)
        {
            Event = myevent;
            LocationName = myevent.Location.Name.ToString();
            UserId = userid;
            foreach (var loc in locations)
            {
                Location.Add(new SelectListItem() { Text = loc.Name.ToString() });
            }
        }

        public EventViewModel(List<Location> locations, string userid)
        {
            UserId = userid;
            foreach (var loc in locations)
            {
                Location.Add(new SelectListItem() { Text = loc.Name.ToString() });
            }
        }

        public EventViewModel()
        {

        }

    }
}
