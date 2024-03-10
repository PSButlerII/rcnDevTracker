using System.Linq;
using ReconDevTrack.Data;
using ReconDevTrack.Models;
using Microsoft.AspNetCore.Identity;
using ReconDevTrack.Areas.Identity.Data;
using static ReconDevTrack.Extentions.ProjectEnums;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;
using System;
using Microsoft.EntityFrameworkCore;
using ReconDevTrack.Extentions;
using Org.BouncyCastle.Asn1.Ocsp;

namespace ReconDevTrack.Services
{
    public class RoomService
    {
        private readonly ReconDevTrackDbContext _context;
        private readonly UserManager<ReconDevTrackUser> _userManager;
        private readonly ILogger<ReconLogger> _logger;

        public RoomService(ReconDevTrackDbContext context, UserManager<ReconDevTrackUser> userManager, ILogger<ReconLogger> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }
        /// <summary>
        /// This method checks if a room is in use
        /// </summary>
        /// <param name="room"></param>
        /// <returns></returns>
        public bool IsRoomInUse(RoomType room)
        {
            return _context.RoomStates.Any(r => r.Room == room && r.IsRoomInUse);
        }

        /// <summary>
        /// This method checks if a user is in a room
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="room"></param>
        /// <returns></returns>
        public bool IsUserInRoom(string userId, RoomType room)
        {
            return _context.chatrooms.Any(r => r.ConnectedUser.Id == userId && r.Room == room);
        }
        
        // create a method to check which room(s) a user is in
        public bool IsUserInAnyRoom(string userId)
        {
            return _context.chatrooms.Any(r => r.ConnectedUser.Id== userId);
        }

        /// <summary>
        /// This method checks if a room is full
        /// </summary>
        /// <param name="room"></param>
        /// <returns></returns>
        public bool IsRoomFull(RoomType room)
        {
            var roomState = GetRoomState(room);
            return roomState.NumberOfUsers >= roomState.MaxUsers;
        }

        /// <summary>
        /// This method is supposed to check if a room is active
        /// </summary>
        /// <param name="room"></param>
        /// <returns></returns>
        public bool isRoomActive(RoomType room)
        {
            var roomState = GetRoomState(room);
            TimeSpan timeDifference = DateTime.Now - roomState.LastUpdated;

            if (timeDifference.TotalMinutes > 10)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// This method adds a user to a room
        /// </summary>
        /// <param name="roomState"></param>
        /// <param name="userConnection"></param>
        public void AddUserToRoomState(RoomState roomState, UserConnection userConnection)
        {
            if (roomState.Occupants == null)
            {
                roomState.Occupants.Add(userConnection);
            }

            if (!roomState.Occupants.Contains(userConnection))
            {
                roomState.Occupants.Add(userConnection);
            }
        }

        public RoomState GetRoomState(RoomType room)
        {
            return _context.RoomStates.FirstOrDefault(r => r.Room == room);
        }

        public async Task<RoomState> GetRoomStateAsync(RoomType room)
        {
            return await _context.RoomStates.FirstOrDefaultAsync(r => r.Room == room);
        }

        public void UpdateRoomState(RoomState roomState)
        {
            try
            {
                _context.RoomStates.Update(roomState);
                
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
            try
            {
                _context.SaveChanges();

            }catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        public Guid CreateNewRoomStateId(RoomType room)
        {
            clearRoomState(room);
            return Guid.NewGuid();
        }

        public void clearRoomState(RoomType room)
        {
            var roomState = GetRoomState(room);
            if (roomState == null)
            {
                _context.RoomStates.Update(roomState);
                _context.SaveChanges();
            }
            else
            {
                roomState.IsRoomInUse = false;
                roomState.NumberOfUsers = 0;
                roomState.Occupants.Clear();
                roomState.SessionOwner = null;
                roomState.SessionOwnerId = null;
                _context.RoomStates.Update(roomState);
                _context.SaveChanges();
            }
        }

        public void CreateRoomState(RoomState roomState)
        {
           
            _context.RoomStates.Add(roomState);
            _context.SaveChanges();
        }

        public int GetNumberOfUsers(RoomType room)
        {
            var roomState = GetRoomState(room);
            if (roomState == null)
            {
                return 0;
            }

            if(roomState.Occupants.Count()<roomState.NumberOfUsers)
            {
                roomState.NumberOfUsers = 0;
                    roomState.Occupants.Clear();
            }
            return roomState.NumberOfUsers;
            // More methods related to room operations...
        }

        public void AddUserConnection(UserConnection userConnection)
        {
            if (!_context.chatrooms.Local.Any(e => e.ChatId == userConnection.ChatId))
            {
               /* var roomState = GetRoomState(userConnection.Room);
                roomState.Occupants.Add(userConnection);*/
                _context.chatrooms.Add(userConnection);
                _context.SaveChanges();
            }
            //_context.SaveChanges();
        }

        public void RemoveUserConnection(UserConnection userConnection)
        {
            try
            {
                _context.chatrooms.Remove(userConnection);
            }
            catch (Exception e)
            {
                Console.WriteLine(e+ ": No User Connections");
                _logger.LogError(e, "No User Connections");
                
            }
            try { 
                _context.SaveChanges();
            }catch (Exception e){
                Console.WriteLine(e + ": Could not Save Changes.");
                _logger.LogError(e, "Could not Save Changes.");
            }
        }

        public string GetChatId(string userId, RoomType room)
        {
            var chatroom = _context.chatrooms.FirstOrDefault(r => r.ConnectedUser.Id == userId && r.Room == room);
            if (chatroom == null || chatroom.ChatId == null)
            {
                var chatId = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
                return chatId; 
            }
            return chatroom.ChatId;
        }

        public void AddUserToRoom(string userId, RoomType room)
        {
            var user = _userManager.FindByIdAsync(userId).Result;
            var roomState = GetRoomState(room);
            var userConnection = new UserConnection
            {
                ChatId = GetChatId(userId, room),
                ConnectedUser = user,
                Room = room
            };
            AddUserToRoomState(roomState, userConnection);
            AddUserConnection(userConnection);
            roomState.NumberOfUsers++;
            UpdateRoomState(roomState);

        }

        public async Task RemoveUserFromRoomAsync(string userId, RoomType room)
        {
            var userConnection = _context.chatrooms.FirstOrDefault(r => r.ConnectedUser.Id == userId && r.Room == room);
            var roomState = GetRoomState(room);
            try
            {
                RemoveUserConnection(userConnection);
            }
            catch (NullReferenceException nre)
            {
                Console.WriteLine("User connection was null: " + nre);
                throw;
            }

            //TODO: Need to make sure that the number of users in the room is getting redudeced and the occupants are getting removed
            if(roomState.NumberOfUsers>0)
                roomState.NumberOfUsers--;
            roomState.Occupants.Remove(userConnection);
            UpdateRoomState(roomState);
        }

        /// <summary>
        /// This method resets the state of a room and removes all users from the room
        /// </summary>
        /// <param name="room"></param>
        public void ResetRoomState(RoomType room)
        {
            var userConnections = _context.chatrooms.Where(r => r.Room == room).ToList();

            foreach (var userConnection in userConnections)
            {
                isRoomActive(room);
                _context.chatrooms.Remove(userConnection);
            }

            var roomState = GetRoomState(room);

            if (roomState != null)
            {
                roomState.IsRoomInUse = false;
                roomState.NumberOfUsers = 0;
                roomState.Occupants.Clear();
                roomState.SessionOwner = null;
                roomState.SessionOwnerId = null;
                _context.RoomStates.Update(roomState);

            }
            else
            {
                roomState = new RoomState
                {
                    Room = room,
                    IsRoomInUse = false,
                    NumberOfUsers = 0,
                    MaxUsers = 5,
                    Occupants = new List<UserConnection>(),
                    SessionOwner = null,
                    SessionOwnerId = null
                };
            }            
            _context.RoomStates.Update(roomState);

            try
            {
                _context.SaveChanges();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                Console.WriteLine("A concurrency conflict occurred: " + ex.Message);

                foreach (var entry in ex.Entries)
                {
                    if (entry.Entity is RoomState)
                    {
                        var proposedValues = entry.CurrentValues;
                        var databaseValues = entry.GetDatabaseValues();

                        if (databaseValues == null)
                        {
                            Console.WriteLine("The entity was deleted by another user.");
                            // reload the entity
                            _context.Entry(entry.Entity).State = EntityState.Detached;

                            // Mark the entry as deleted
                            entry.State = EntityState.Deleted;

                            // Or mark the entry as modified
                            // entry.State = EntityState.Modified;

                            // Or handle the exception in some other way

                            // Save the changes
                            _context.SaveChanges();

                            // Update the values of the entity that failed to save
                            // entry.OriginalValues.SetValues(databaseValues);

                            // Save the changes again
                            // _context.SaveChanges();

                            // Or handle the exception in some other way


                        }
                        else
                        {
                            foreach (var property in proposedValues.Properties)
                            {
                                var proposedValue = proposedValues[property];
                                var databaseValue = databaseValues[property];

                                // Decide what value should be set based on your logic
                                // For simplicity, let's assume database values win
                                proposedValues[property] = databaseValue;
                            }

                            // Mark the entry as unchanged (or you could set the new values as needed)
                            entry.State = EntityState.Unchanged;
                        }
                    }
                }

                // Optionally, retry the save operation if it makes sense in your scenario
                // Note: You may need to re-apply any updates or adjustments based on the conflict resolution
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }


        public RoomState GetRoomStateById(Guid roomStateId)
        {
            return _context.RoomStates.FirstOrDefault(r => r.RoomStateId == roomStateId);
        }

        public UserConnection GetUserConnectionByChatId(string chatId)
        {
            return _context.chatrooms.FirstOrDefault(r => r.ChatId == chatId);
        }

        public UserConnection GetUserConnection(string userId, RoomType room)
        {
            return _context.chatrooms.FirstOrDefault(r => r.ConnectedUser.Id == userId && r.Room == room);
        }

        public UserConnection RemoveUserFromRoomState(RoomState roomState, UserConnection userConnection)
        {
            roomState.Occupants.Remove(userConnection);
            return userConnection;
        }

        public void RemoveUserFromRoomState(UserConnection userConnection)
        {
            var roomState = GetRoomState(userConnection.Room);
            roomState.Occupants.Remove(userConnection);
            _context.RoomStates.Update(roomState);
            _context.SaveChanges();
        }

        /// <summary>
        /// This method is used to get the room a user is in
        /// </summary>
        /// <param name="room"></param>
        /// <returns></returns>
        public string GetSessionOwnerId(RoomType room)
        {
            var roomState = GetRoomState(room);
            if(roomState == null)
            {
                return null;
            }
            string sessionOwner = roomState.SessionOwnerId;
            return sessionOwner;
        }

        public IEnumerable<ReconDevTrackUser> GetUsersInRoom(RoomType room)
        {
            var userConnections = _context.chatrooms.Where(r => r.Room == room).ToList();
            var users = new List<ReconDevTrackUser>();
            foreach (var userConnection in userConnections)
            {
                users.Add(userConnection.ConnectedUser);
            }

            return users;
        }
        
        // make a method that sets the session owner of a room
        public void SetSessionOwner(RoomType room, string userId)
        {
            var roomState = GetRoomState(room);
            roomState.SessionOwnerId = userId;
            _context.RoomStates.Update(roomState);
            _context.SaveChanges();
        }
    }
}
