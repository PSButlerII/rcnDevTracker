using ReconDevTrack.Areas.Identity.Data;
using ReconDevTrack.Extentions;

namespace ReconDevTrack.Models
{
    internal class WaitingRoomModel
    {
        public ProjectEnums.RoomType Room { get; set; }
        public virtual RoomState RoomState { get; set; }
        public virtual ReconDevTrackUser User { get; set; }
    }
}