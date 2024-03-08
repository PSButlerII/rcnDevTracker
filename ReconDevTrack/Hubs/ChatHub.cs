using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using ReconDevTrack.Areas.Identity.Data;
using ReconDevTrack.Data;
using ReconDevTrack.Services;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using static ReconDevTrack.Extentions.ProjectEnums;

namespace ReconDevTrack.Hubs
{
    public class ChatHub : Hub
    {
        private readonly RoomService _roomService;

        /// <summary>
        /// Use a ConcurrentDictionary to safely handle connections from multiple threads
        /// </summary>
        private static ConcurrentDictionary<string, string> _users = new ConcurrentDictionary<string, string>();

        public class RTCSessionDescription
        {
            public string Type { get; set; }
            public string Sdp { get; set; }
        }
        public ChatHub(RoomService roomService)
        {
            _roomService = roomService;
        }

        /// <summary>
        ///  
        /// </summary>
        /// <returns></returns>
        public override Task OnConnectedAsync()
        {
            var connectionId = Context.ConnectionId;
            var username = Context.User.Identity.Name; // Assuming users are identified by their name

            _users.TryAdd(connectionId, username);

            // Inform all clients about the new user list
            Clients.All.SendAsync("UpdateUserList", _users.Values.ToList());

            return base.OnConnectedAsync();
        }

        /// <summary>
        ///  
        /// </summary>
        /// <param name="exception"></param>
        /// <returns></returns>
        public override Task OnDisconnectedAsync(Exception exception)
        {
            var connectionId = Context.ConnectionId;
            _users.TryRemove(connectionId, out _);

            // Inform all clients about the updated user list
            Clients.All.SendAsync("UpdateUserList", _users.Values.ToList());

            return base.OnDisconnectedAsync(exception);
        }

        /// <summary>
        /// This method sends a message to all users
        /// </summary>
        /// <param name="user"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }

        /// <summary>
        /// This method receives a message from a user
        /// </summary>
        /// <param name="user"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public async Task ReceiveMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }

        /// <summary>
        /// Sending an offer to another user
        /// </summary>
        /// <param name="targetUserId"></param>
        /// <param name="offer"></param>
        /// <returns></returns>
        public async Task SendOffer(string targetUserId, RTCSessionDescription offer)
        {
            try
            {
                await Clients.User(targetUserId).SendAsync("ReceiveOffer", Context.UserIdentifier, offer);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex);
            }
        }

        /// <summary>
        /// This method receives an offer from another user
        /// </summary>
        /// <param name="targetUserId"></param>
        /// <param name="offer"></param>
        /// <returns></returns>
        public async Task ReceiveOffer(string targetUserId, RTCSessionDescription offer)
        {
            await Clients.User(targetUserId).SendAsync("ReceiveOffer", Context.UserIdentifier, offer);
        }

        /// <summary>
        /// Sending an answer in response to an offer
        /// </summary>
        /// <param name="targetUserId"></param>
        /// <param name="answer"></param>
        /// <returns></returns>
        public async Task SendAnswer(string targetUserId, string answer)
        {
            await Clients.User(targetUserId).SendAsync("ReceiveAnswer", Context.UserIdentifier, answer);
        }

        /// <summary>
        /// This method receives an answer from another user
        /// </summary>
        /// <param name="targetUserId"></param>
        /// <param name="answer"></param>
        /// <returns></returns>
        public async Task ReceiveAnswer(string targetUserId, string answer)
        {
            await Clients.User(targetUserId).SendAsync("ReceiveAnswer", Context.UserIdentifier, answer);
        }

        /// <summary>
        /// Exchanging ICE candidates
        /// </summary>
        /// <param name="targetUserId"></param>
        /// <param name="iceCandidate"></param>
        /// <returns></returns>
        public async Task SendIceCandidate(string targetUserId, string iceCandidate)
        {
            await Clients.User(targetUserId).SendAsync("ReceiveIceCandidate", Context.UserIdentifier, iceCandidate);
        }

        /// <summary>
        /// This method receives an ICE candidate from another user
        /// </summary>
        /// <param name="targetUserId"></param>
        /// <param name="iceCandidate"></param>
        /// <returns></returns>
        public async Task ReceiveIceCandidate(string targetUserId, string iceCandidate)
        {
            await Clients.User(targetUserId).SendAsync("ReceiveIceCandidate", Context.UserIdentifier, iceCandidate);
        }

        /// <summary>
        /// New user requesting to join a room
        /// </summary>
        /// <param name="roomName"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task RequestJoinRoom(RoomType roomName)
        {
            // Here, we're assuming that there's a method to get the roomAdminId. 
            // You might need to implement this based on how you manage rooms and admins.
            var roomAdminId = await GetRoomAdminId(roomName);
            Console.WriteLine("RequestJoinRoom called from : " + Context.UserIdentifier +": username:"+ Context.User.Identity.Name+ " " + "Room name: " + roomName +" To roomAdminId: " + roomAdminId);
            string message = $"RequestJoinRoom called from :{Context.UserIdentifier}, username: {Context.User.Identity.Name},  Room name: {roomName}, To roomAdminId: {roomAdminId}";

            // Notify the room admin about this join request.
            // This is suppose to be a private message to the room admin, but it never makes it to the client
            try
            {
                await Clients.User(roomAdminId).SendAsync("JoinRequest", roomName/*, Context.UserIdentifier, roomName*/);
            }
            catch (Exception e) 
            {
                Console.WriteLine(e.Message);
            }

        }

        public async Task JoinRequest(RoomType roomName, string userId)
        {
            // Retrieve the room admin's user ID for the specified room
            var roomAdminId = await GetRoomAdminId(roomName);

            // Log for debugging purposes
            Console.WriteLine($"JoinRequest called for room: {roomName} by user: {Context.UserIdentifier}, notifying roomAdminId: {roomAdminId}");

            // Try to notify the room admin about the join request
            try
            {
                string message = $"JoinRequest called for room: {roomName} by user: {Context.UserIdentifier}, notifying roomAdminId: {roomAdminId}";
                // Send a join request notification to the room admin
                await Clients.User(roomAdminId).SendAsync("ReceiveNotification", $"{Context.UserIdentifier} is waiting to join the room");

                await Clients.User(roomAdminId).SendAsync("JoinRequest", roomName, userId);
                // open model to accept or reject the request


            }
            catch (Exception e)
            {
                // Log any exceptions
                Console.WriteLine($"Error in sending JoinRequest: {e.Message}");
            }
        }


        public async Task NotifySessionOwner(string message)
        {
            var roomAdminId = await GetRoomAdminId(RoomType.General);
            await Clients.User(roomAdminId).SendAsync("ReceiveNotification", message);
        }

        /*public async Task UserJoinRequest(string userId, RoomType roomName)
        {
            Console.WriteLine("JoinRequest: " +  userId + " " + "Room name: "+ roomName);
            await Clients.User(userId).SendAsync("JoinRequest", Context.UserIdentifier,roomName);
        }*/

        /// <summary>
        /// Room admin's response to the join request
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="isAllowed"></param>
        /// <returns></returns>
        public async Task RespondToJoinRequest(string userId, bool isAllowed)
        {
            if (isAllowed)
            {
                // If allowed, add user to the group (representing the room).
                await Groups.AddToGroupAsync(Context.ConnectionId, "roomName");
            }

            // Notify the requesting user about the decision.
            await Clients.User(userId).SendAsync("JoinResponse", isAllowed);
        }

        public async Task LeaveRoom(string roomName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomName);
            // Optional: Send a message to the room announcing a user has left
        }
        /// <summary>
        /// This method updates the user list
        /// </summary>
        /// <returns></returns>
        public async Task UpdateUserList()
        {
            await Clients.All.SendAsync("UpdateUserList", _users.Values.ToList());
        }


        /// <summary>
        /// This method sends a message to a specific user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task UserLeaving(string userId)
        {
            await Clients.User(userId).SendAsync("UserLeaving");
        }


        /// <summary>
        /// This method sends a message to a specific user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task UserLeft(string userId)
        {
            await Clients.User(userId).SendAsync("UserLeft");
        }

        /// <summary>
        /// This method sends a message to a specific user
        /// </summary>
        /// <param name="room"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        private async Task<string> GetRoomAdminId(RoomType room)
        {
            var roomState = await _roomService.GetRoomStateAsync(room);
            
            return roomState.SessionOwnerId;
        }

        public async Task RemoveFromWaiting(string userId)
        {
            await Clients.All.SendAsync("RemoveFromWaiting", userId);
            


        }   
    }
}
