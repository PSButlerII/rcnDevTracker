using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ReconDevTrack.Areas.Identity.Data;
using ReconDevTrack.Services;

namespace ReconDevTrack.Pages
{
    using static ReconDevTrack.Extentions.ProjectEnums;

    public class RoomSelectionModel : PageModel
    {
        private readonly UserManager<ReconDevTrackUser> _userManager;
        private readonly RoomService _roomService;


        // This is the constructor for the RoomSelectionModel class. It takes two parameters, userManager and roomService. The constructor allows the RoomSelectionModel to access the UserManager and RoomService classes.

        public RoomSelectionModel(UserManager<ReconDevTrackUser> userManager /*,RoomService roomService*/)
        {
            _userManager = userManager;
           // _roomService = roomService;
        /*    if(_roomservice.getroomstate(roomtype.general) == null)
            {
                _roomservice.resetroomstate(roomtype.general);
            }*/
        }

        public string UserLastname { get; private set; }

        [BindProperty]
        public RoomType SelectedRoom { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            if (user != null && !string.IsNullOrEmpty(user.LastName))
            {
                UserLastname = user.LastName;
            }
            List<string> rooms = Enum.GetNames(typeof(RoomType)).ToList();
            ViewData["Rooms"] = rooms ?? new List<string>();
            return Page();
        }

        public IActionResult CreateRoomSelection()
        {
            return Page();
        }

    }
}
