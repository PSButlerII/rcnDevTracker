using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using ReconDevTrack.Areas.Identity.Data;
using ReconDevTrack.Data;
using ReconDevTrack.Hubs;
using ReconDevTrack.Models;
using ReconDevTrack.Pages;
using ReconDevTrack.Services;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;
using static ReconDevTrack.Extentions.ProjectEnums;

namespace ReconDevTrack.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [Authorize]
    public class ChatroomController : Controller
    {
        private readonly ReconDevTrackDbContext _context;
        private readonly UserManager<ReconDevTrackUser> _userManager;
        private readonly RoomService _roomService;
        private readonly IHubContext<ChatHub> _hubContext;
        //public RoomState roomState;
        public UserConnection userConnection;
        public WaitingRoomService _waitingRoomService;

        /// <summary>
        ///  
        /// </summary>
        /// <param name="context"></param>
        /// <param name="userManager"></param>
        /// <param name="roomService"></param>
        public ChatroomController(ReconDevTrackDbContext context, UserManager<ReconDevTrackUser> userManager, RoomService roomService, IHubContext<ChatHub> hubContext, WaitingRoomService waitingRoomService)
        {
            _context = context;
            _userManager = userManager;
            _roomService = roomService;
            _hubContext = hubContext;
            _waitingRoomService = waitingRoomService;
        }

        /// <summary>
        ///   
        /// </summary>
        /// <param name="chatId"></param>
        /// <param name="roomStateId"></param>
        /// <returns></returns>
        public async Task<IActionResult> IndexAsync(string chatId, Guid roomStateId,string fullname,RoomState roomState,RoomType room)
        {
            roomState = _roomService.GetRoomState(room);
            ViewData["roomState"] = roomState;
            ViewData["roomId"] = roomStateId == roomState.RoomStateId? roomStateId:roomState.RoomStateId;
            ViewData["chatId"] = chatId;
            ViewData["fullname"] = fullname;
            ViewData["room"] = room;

            string sessionOwnerId = _roomService.GetSessionOwnerId(room);
            if (sessionOwnerId == null)
            {
               return RedirectToAction("RoomSelection");
            }
            string message = "The RoomSelection page is active!";
            await _hubContext.Clients.User(sessionOwnerId).SendAsync("ReceiveNotification", message);
            // How can i get the waiting list for the room

            // Get the waiting list for the room
            // If the waiting list is not empty, send a message to the session owner

            List<string> users = _waitingRoomService.GetWaitingList(room);
            string waitingRoomUser = _waitingRoomService.GetWaitingList(room).FirstOrDefault();
          
            // await _hubContext.Clients.User(sessionOwnerId).SendAsync("ReceiveNotification", $"{waitingRoomUser} is waiting to join the room");
            // await _hubContext.Clients.User(sessionOwnerId).SendAsync("JoinRequest", roomState.Room);
            var model = new ChatViewModel
            {
                RoomState = roomState,
                UserConnection = userConnection,
                FullName = fullname,
                user = _userManager.GetUserAsync(HttpContext.User).Result
            };
            return View(model);
        }

        /// <summary>
        ///  
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> RoomSelectionAsync()
        {
            var model = new RoomSelectionModel(_userManager/*,_roomService*/);

            return View("RoomSelection", model);
        }

        /// <summary>
        ///  This method is used to join a room. It creates a new room state if the room is empty and adds the user to the room. If the room is not empty, it adds the user to a waiting list.
        /// </summary>
        /// <param name="lastName"></param>
        /// <param name="room"></param>
        /// <returns></returns>
        public async Task<IActionResult> JoinRoomAsync(string lastName, RoomType room)
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);
            var chatId = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
            string sessionOwnerId;

            var roomState = await _roomService.GetRoomStateAsync(room);
            if(roomState != null && roomState.Occupants.Count == 0 )
            {
                _roomService.ResetRoomState(room);
            }
            var numberOfUsers = _roomService.GetNumberOfUsers(room);

            var userConnection = new UserConnection
            {
                ConnectedUser = user,
                Room = room,
                ChatId = chatId
            };

            if (roomState == null && numberOfUsers == 0)
            {
                roomState = new RoomState
                {
                    Room = room,
                    IsRoomInUse = true,
                    SessionOwner = user,
                    SessionOwnerId = user.Id,
                    NumberOfUsers = 1, // First user in the room
                    //Occupants = new List<UserConnection> { userConnection }
                };
                // I think I should call this after the UserConnection is created
                sessionOwnerId = user.Id;
                userConnection.RoomState=roomState;
                userConnection.RoomStateId = roomState.RoomStateId;
                // Should add the role of session owner to the user
                if(!await _userManager.IsInRoleAsync(user, "SessionOwner"))
                    await _userManager.AddToRoleAsync(user, "SessionOwner");
                _roomService.AddUserConnection(userConnection);
                _roomService.AddUserToRoomState(roomState, userConnection);
                //_roomService.CreateRoomState(roomState);
            }
            else
            {
                if (!_roomService.IsUserInRoom(user.Id, room))
                {
                    // Add the user to a waiting list
                    // Return a view indicating the user is waiting for acceptance
                    _waitingRoomService.AddToWaitingList(room, user.Id);
                    sessionOwnerId = _roomService.GetSessionOwnerId(room);
                    string message = $"User '{user.UserName}' ID: {user.Id} has entered the waiting room";
                    await _hubContext.Clients.User(sessionOwnerId).SendAsync("ReceiveNotification", message);
                    //this doesn't seem to be working
                    // await _hubContext.Clients.User(sessionOwnerId).SendAsync("JoinRequest", room);
                    return View("WaitingRoom", new WaitingRoomModel
                    {
                        RoomState = roomState,
                        Room = room,
                        User = user
                    });
                }
            }
            //sessionOwnerId = _roomService.GetSessionOwnerId(room);

            return RedirectToAction("Index", "Chatroom", new { chatId = userConnection.ChatId, roomStateId = roomState.RoomStateId, fullname = user.FullName, RoomState = roomState, Room = room });
        }

        /// <summary>
        /// This 
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="room"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AcceptUserAsync(string userId, RoomType room)
        {
            try
            {
                _roomService.AddUserToRoom(userId, room);

                var user = await _userManager.FindByIdAsync(userId);
                var roomState = _roomService.GetRoomState(room);
                var userConnection = _roomService.GetUserConnection(userId, room);

                if (userConnection == null)
                {
                    try
                    {
                        userConnection = new UserConnection
                        {
                            ConnectedUser = user,
                            Room = room,
                            ChatId = Convert.ToBase64String(Guid.NewGuid().ToByteArray())
                        };
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e);
                        throw new Exception("User connection was null: " + e);
                    }
                }

                await _hubContext.Clients.User(userId).SendAsync("RefreshOrNavigate", new
                {
                    url = Url.Action("Index", "Chatroom", new { chatId = userConnection.ChatId, roomStateId = roomState.RoomStateId, fullname = user.FullName, RoomState = roomState, Room = room })
                });

                return Json(new { success = true });
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }   

        public async Task<IActionResult> RejectUserAsync(string userId, RoomType room)
        {
            var user = await _userManager.FindByIdAsync(userId);
            var userConnection = _roomService.GetUserConnection(userId, room);

            _roomService.RemoveUserConnection(userConnection);
            _roomService.RemoveUserFromRoomState(userConnection);
            _roomService.UpdateRoomState(_roomService.GetRoomState(room));

            return RedirectToAction("RoomSelection","Chatroom");
        }

        /// <summary>
        /// This method is used to leave the room. It removes the user from the room and resets the room state. It also removes the role of session owner from the user.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="room"></param>
        /// <returns></returns>
        public async Task<IActionResult> LeaveRoomAsync(string userId, RoomType room)
        {
            var user = await _userManager.FindByIdAsync(userId);
            room = GetUsersRoom(userId);

            await _roomService.RemoveUserFromRoomAsync(userId, room);
            try
            {
              /*  if(await _userManager.IsInRoleAsync(user, "SessionOwner"))
                    await _userManager.RemoveFromRoleAsync(user, "SessionOwner");*/
              // Since this is getting called the room is closed.  If any of the users in the roomm have the role of session owner, remove it
                if (_roomService.GetNumberOfUsers(room) == 0)
                {
                    var users = _roomService.GetUsersInRoom(room);
                    foreach (var u in users)
                    {
                        if (await _userManager.IsInRoleAsync(u, "SessionOwner"))
                            await _userManager.RemoveFromRoleAsync(u, "SessionOwner");
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
            return RedirectToAction("RoomSelection");
        }

        /// <summary>
        ///   
        /// </summary>
        /// <param name="room"></param>
        /// <returns></returns>
        public IActionResult OnPost(string room)
        {
            List<string> rooms = Enum.GetNames(typeof(RoomType)).ToList();
            ViewData["Rooms"] = rooms;

            return RedirectToAction("Index", "Chatroom", new { room = room });
        }

        /// <summary>
        /// This method is used to get the room of the user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public RoomType GetUsersRoom(string userId)
        {
            /*  var user = await _userManager.GetUserAsync(HttpContext.User);
              var userRoom = _roomService.GetUsersRoom(user);*/
            //  Check if the user is in any of the rooms in the enum using a loop and the IsUserInRoom method
            //  If the user is in a room, return the room type
            //List<RoomType> rooms = new List<RoomType>();
            foreach (RoomType roomType in Enum.GetValues(typeof(RoomType)))
            {
                if (_roomService.IsUserInRoom(userId, roomType))
                {
                    return roomType;
                }               
            }
            return RoomType.None; 

        }

        // I need to get the current Wai

    }
}
