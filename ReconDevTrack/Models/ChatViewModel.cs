using Microsoft.AspNetCore.Identity;
using ReconDevTrack.Areas.Identity.Data;

namespace ReconDevTrack.Models
{
    public class ChatViewModel
    {
        public UserConnection UserConnection { get; set; }
        public RoomState RoomState { get; set; }
        public string FullName { get; set; }
        public ReconDevTrackUser user { get; set; }
    }
}
