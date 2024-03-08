using static ReconDevTrack.Extentions.ProjectEnums;

namespace ReconDevTrack.Services
{
    public class WaitingRoomService
    {
        private readonly Dictionary<RoomType, List<string>> _waitingLists = new();

        public void AddToWaitingList(RoomType room, string userId)
        {
            if (!_waitingLists.ContainsKey(room))
            {
                _waitingLists[room] = new List<string>();
            }
            _waitingLists[room].Add(userId);
        }

        public List<string> GetWaitingList(RoomType room)
        {
            if (_waitingLists.ContainsKey(room))
            {
                return _waitingLists[room];
            }
            return new List<string>();
        }

        public void RemoveFromWaitingList(RoomType room, string userId)
        {
            if (_waitingLists.ContainsKey(room))
            {
                _waitingLists[room].Remove(userId);
            }
        }

        // get the number of users in the waiting list
        public int GetWaitingListCount(RoomType room)
        {
            if (_waitingLists.ContainsKey(room))
            {
                return _waitingLists[room].Count;
            }
            return 0;
        }

       
        // Additional methods as needed...
    }
}
